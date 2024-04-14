using System;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Contents.Models;
using HD.Station.Metadata.V2;
using Newtonsoft.Json.Linq;

namespace HD.Station.Contents.SqlServer
{
    public static class ContentManagerExtensions
    {
        public static async Task<IQueryable<Content>> QueryAsync(this IContentsManager manager, AdvanceFilterModel model, IMetadataProvider metadataProvider, string metadataKey, ContentsDbContext contentsDbContext, params Guid[] censorshipProviders)
        {
            var contents = await manager.GetQueryByFilterProfileWithTitleAsync(model.FilterProfile, model.ToFulltextFilterModel(), model.MaterialStatus, model.TitleVI, censorshipProviders);
            if (contents == null)
            {
                return null;
            }
            if (model.CreatedDate.HasValue)
            {
                contents = contents.Where(a => a.CreatedDate.Date == model.CreatedDate.Value.Date);
            }
            else if (model.StartDate.HasValue)
            {
                contents = contents.Where(a => a.CreatedDate.Date >= model.StartDate.Value.Date && a.CreatedDate.Date <= model.EndDate.Value.Date);
            }
            if (model.BroadcastDate.HasValue)
            {
                contents = contents.Where(a => a.BroadcastDate.Value.Date == model.BroadcastDate.Value.Date);
            }
            else if (model.StartBroadcastDate.HasValue)
            {
                contents = contents.Where(a => a.BroadcastDate.Value.Date >= model.StartBroadcastDate.Value.Date && a.BroadcastDate.Value.Date <= model.EndBroadcastDate.Value.Date);
            }
            var subjectIds = model.SubjectIds ?? new Guid[0];
            var programmeIds = model.ProgrammeIds ?? new Guid[0];
            var programmeGroupIds = model.ProgrammeGroupIds ?? new Guid[0];
            
            var groupIds = model.GroupIds ?? new Guid[0];
            var channelId = model.ChannelId;
            var origin = model.Origin;
            var subjects = contentsDbContext.ContentSubjects;
            var channelProgrammes = contentsDbContext.ProgrammeChannels;
            var programmeGIds = new Guid[0];
            if (programmeGroupIds.Length > 0)
            {
                var programmesData = contentsDbContext.Programmes;
                programmeGIds = programmesData.Where(p => programmeGroupIds.Contains(p.ProgrammeGroupId ?? Guid.Empty)).Select(p => p.Id).ToArray();
            }
            contents = contents.Where(content => subjectIds.Length == 0
                                                || subjects.Where(cs => cs.ContentId == content.Id && subjectIds.Contains(cs.SubjectId)).Count() > 0)
                                .Where(content => programmeIds.Length == 0 || programmeIds.Contains(content.ProgrammeId))
                                .Where(content => programmeGroupIds.Length == 0 || (programmeGIds.Length > 0 && programmeGIds.Contains(content.ProgrammeId)))
                                .Where(content => !content.OUId.HasValue || groupIds.Length == 0 || groupIds.Contains(content.OUId.Value));
            if (channelId.HasValue && !programmeIds.Any())
            {
                var programmes = channelProgrammes.Where(c => c.ChannelId == channelId.Value)
                        .Select(c => c.ProgrammeId);
                contents = contents.Where(c => programmes.Contains(c.ProgrammeId));
            }
           
            if (model.GenreIds?.Any() ?? false)
            {
                var genreIds = model.GenreIds;
                contents = contents.Where(c => c.ContentGenres.Any(cg => genreIds.Contains(cg.GenreId)));
            }
            if (origin != null)
            {
                var episodes = contentsDbContext.ContentEpisodes.Where(e => e.SerializedProperties.Contains("Origin") && e.SerializedProperties.Contains(origin) && contents.Select(c => c.Id).Contains(e.Id));
                if (episodes.Any())
                {
                    var episodeIds = episodes.ToList().Where(e => e.Properties["Origin"].ToString() == origin).Select(e => e.Id);
                    contents = contents.Where(c => episodeIds.Contains(c.Id));
                }
            }
            #region Tested
            // var json = "{\"condition\": \"or\", \"rules\": [{\"field\": \"Episode.Director\", \"operator\":\"contains\", \"type\":\"string\",\"value\":\"dung\"},{\"field\": \"Description\", \"operator\":\"contains\", \"type\":\"string\",\"value\":\"dung\"}]}";

            //contents = contents.WhereJsonRules(json);

            //contents = contents.WhereJson("SerializedProperties", "$.FinancialAccepted", "true", true);
            #endregion
            var matchExactlyTypes = new ComponentModel.FormInputType[] {
                            ComponentModel.FormInputType.Select, ComponentModel.FormInputType.Checkbox,
                            ComponentModel.FormInputType.InlineCheckbox, ComponentModel.FormInputType.Radio,
                            ComponentModel.FormInputType.InlineRadio
                        };
            if (model.ContentEpisode != null)
            {
                //filter content Episode
                var fieldsets = await metadataProvider.GetMetadataFieldSetsAsync(metadataKey,
                model, default, ComponentModel.FormMode.Edit);
                if (fieldsets.Fieldsets?.Any(fs => fs.Name == nameof(AdvanceFilterModel.ContentEpisode)) ?? false)
                {
                    var episodeFieldset = fieldsets.Fieldsets.First(fs => fs.Name == nameof(AdvanceFilterModel.ContentEpisode));
                    foreach (var field in episodeFieldset.MetadataFields)
                    {
                        if (field.DataField.Name != "Item") // extra field of object that has indexer
                        {
                            var property = typeof(ContentEpisode).GetProperty(field.DataField.Name);
                            if (property != null)
                            {
                                var val = property.GetValue(model.ContentEpisode);
                                var defaultOfType = GetDefaultValue(property.PropertyType);
                                if (val != defaultOfType && field != null)
                                {
                                    if (typeof(string).IsAssignableFrom(property.PropertyType))
                                    {
                                        var stringVal = val.ToString().Trim();
                                        if (!string.IsNullOrEmpty(stringVal))
                                        {
                                            contents = contents.Search($"Episode.{property.Name}", stringVal);
                                        }
                                    }
                                    else
                                    {
                                        contents = contents.Where(ExpressionUtils.BuildPredicate<Content>($"Episode.{property.Name}", "==", val));
                                    }
                                }
                            }
                            else if (model.ContentEpisode.ChangedProperties.Contains(field.DataField.Name) && !string.IsNullOrEmpty(model.ContentEpisode[field.DataField.Name]?.ToString()))
                            {

                                var matchExactly = field.DataFieldModel != null
                                    && matchExactlyTypes.Contains(field.DataFieldModel.CustomType);

                                contents = contents.WhereJson(c => c.Episode.SerializedProperties, $"$.{field.DataField.Name}", model.ContentEpisode[field.DataField.Name].ToString(), matchExactly);
                            }
                        }

                    }


                }
            }

            if (model.ChangedProperties.Any(p => !string.IsNullOrEmpty(model[p]?.ToString())))
            {
                foreach (var p in model.ChangedProperties.Where(p => !string.IsNullOrEmpty(model[p]?.ToString())))
                {
                    var field = await metadataProvider.GetFieldAsync<AdvanceFilterModel>(metadataKey, p);

                    var matchExactly = field.DataFieldModel != null
                        && matchExactlyTypes.Contains(field.DataFieldModel.CustomType);

                    if (field.DataFieldModel.CustomType == ComponentModel.FormInputType.Multiselect && (JArray.FromObject(model[field.DataField.Name]).ToObject<string[]>().Length == 0 ||
                        (JArray.FromObject(model[field.DataField.Name]).ToObject<string[]>().Length == 1 && string.IsNullOrEmpty(JArray.FromObject(model[field.DataField.Name]).ToObject<string[]>().First()))
                        ))
                    {
                        continue;
                    }

                    var property = typeof(Content).GetProperty(p);
                    if (property != null)
                    {
                        if (typeof(string).IsAssignableFrom(property.PropertyType))
                        {
                            var stringVal = model[p].ToString().Trim();
                            if (!string.IsNullOrEmpty(stringVal))
                            {

                                contents = contents.Search(property.Name, stringVal);
                            }
                        }
                        else
                        {
                            contents = contents.Where(ExpressionUtils.BuildPredicate<Content>(property.Name, "==", model[p]));
                        }
                    }
                    else
                    {
                        if (field.DataFieldModel.CustomType == ComponentModel.FormInputType.Multiselect)
                        {
                            try
                            {
                                var values = JArray.FromObject(model[field.DataField.Name]).ToObject<string[]>();
                                contents = contents.Where(a => ContentDbFunctions.JsonDeepFilter(a.Id, $"$.{p}", string.Join(";", values)));
                            }
                            catch (Exception ex)
                            {
                                contents = contents.WhereJson(c => c.SerializedProperties, $"$.{p}", model[p].ToString(), matchExactly);
                            }
                        }
                        else
                        {
                            contents = contents.WhereJson(c => c.SerializedProperties, $"$.{p}", model[p].ToString(), matchExactly);
                        }
                    }
                }
            }

            return contents;
        }

        private static object GetDefaultValue(Type t)
        {
            if (t.IsValueType)
                return Activator.CreateInstance(t);

            return null;
        }
    }
}
