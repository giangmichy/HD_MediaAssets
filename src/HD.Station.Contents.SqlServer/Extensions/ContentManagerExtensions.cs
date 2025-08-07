using System;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Contents.Models;
using HD.Station.Metadata.V2;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;

namespace HD.Station.Contents.SqlServer
{
    public static class ContentManagerExtensions
    {
        public static async Task<IQueryable<Content>> QueryAsync(this IContentsManager manager, AdvanceFilterModel model, List<RequestFilterModel>? request,
            IMetadataProvider metadataProvider, string metadataKey, ContentsDbContext contentsDbContext, params Guid[] censorshipProviders)
        {
            var contents = await manager.GetQueryByFilterProfileAsync(model.FilterProfile, model.ToFulltextFilterModel(), model.MaterialStatus, censorshipProviders);
            if (contents == null)
            {
                return null;
            }
            if (request != null && request.Count > 0)
            {
                foreach (var pro in request)
                {
                    var proName = pro.PropertyName ?? "";
                    var proValue = pro.PropertyValue?.ToString() ?? "";
                    //var filterText = $"%{proValue.Replace(' ', '%')}%";
                    var filterText = $"%{Regex.Replace(proValue, @"\W+", "%")}%";
                    var checkEpisode = proName.IndexOf("_");
                    if (checkEpisode >= 0)
                    {
                        proName = proName.Split('_')[1];
                        Type epi = typeof(ContentEpisode);
                        var property = epi.GetProperty(proName);
                        if (property != null)
                        {
                            if (typeof(string).IsAssignableFrom(property.PropertyType))
                            {
                                if (!string.IsNullOrEmpty(proValue))
                                {
                                    contents = contents.Search($"Episode.{proName}", proValue);
                                }
                            }
                            else
                            {
                                contents = contents.Where(ExpressionUtils.BuildPredicate<Content>($"Episode.{proName}", "==", proValue));
                            }
                        }
                        else
                        {
                            //Search in properties of episode
                            var episodes = contentsDbContext.ContentEpisodes.Where(e => e.SerializedProperties.Contains(proName) && e.SerializedProperties.Contains(proValue) && contents.Select(c => c.Id).Contains(e.Id));
                            if (episodes.Any())
                            {
                                var episodeIds = episodes.Where(c => EF.Functions.Like(ContentDbFunctions.JsonValue(c.SerializedProperties, $"lax $.{proName}"), filterText)).Select(e => e.Id);
                                contents = contents.Where(c => episodeIds.Contains(c.Id));
                            }
                            else
                            {
                                contents = null;
                            }
                        }
                    }
                    else
                    {
                        Type cont = typeof(Content);
                        PropertyInfo property = typeof(Content).GetProperties().Where(p => p.Name == proName).FirstOrDefault();
                        if (cont.GetProperty(proName) != null)
                        {
                            contents = contents.Where(c => EF.Functions.Like(EF.Property<string>(c, proName), filterText));
                        }
                        else
                        {
                            contents = contents.Where(c => EF.Functions.Like(ContentDbFunctions.JsonValue(c.SerializedProperties, $"lax $.{proName}"), filterText));
                        }
                    }
                }
            }
            if(model.ContentTypeId.HasValue)
            {
                contents = contents.Where(c => c.ContentTypeId == model.ContentTypeId.Value);
            }
            else
            {
                contents = contents.Where(c => !c.ContentTypeId.HasValue);
            }
            if (model.CreatedDate.HasValue)
            {
                contents = contents.Where(a => a.CreatedDate.Date == model.CreatedDate.Value.Date);
            }
            else if (model.StartDate.HasValue && model.EndDate.HasValue)
            {
                contents = contents.Where(a => a.CreatedDate.Date >= model.StartDate.Value.Date && a.CreatedDate.Date <= model.EndDate.Value.Date);
            }

            if (model.EndDate.HasValue)
            {
                contents = contents.Where(a => a.CreatedDate.Date <= model.EndDate.Value.Date);
            }
            if (model.StartDate.HasValue)
            {
                contents = contents.Where(a => a.CreatedDate.Date >= model.StartDate.Value.Date);
            }

            if (model.BroadcastDate.HasValue)
            {
                contents = contents.Where(a => a.BroadcastDate.Value.Date == model.BroadcastDate.Value.Date);
            }
            else if (model.StartBroadcastDate.HasValue && model.EndBroadcastDate.HasValue)
            {
                contents = contents.Where(a => a.BroadcastDate.Value.Date >= model.StartBroadcastDate.Value.Date && a.BroadcastDate.Value.Date <= model.EndBroadcastDate.Value.Date);
            }

            if (model.EndBroadcastDate.HasValue)
            {
                contents = contents.Where(a => a.BroadcastDate.Value.Date <= model.EndBroadcastDate.Value.Date);
            }
            if (model.StartBroadcastDate.HasValue)
            {
                contents = contents.Where(a => a.BroadcastDate.Value.Date >= model.StartBroadcastDate.Value.Date);
            }


            var subjectIds = model.SubjectIds ?? new Guid[0];
            if (subjectIds.Length > 0)
            {
                contents = contents.Where(c => c.ContentSubjects.Any(cs => subjectIds.Contains(cs.SubjectId)));
            }

            var programmePredicate = PredicateBuilder.New<Programme>();

            var programmeIds = model.ProgrammeIds ?? new Guid[0];
            if (programmeIds.Length > 0)
            {
                programmePredicate = programmePredicate.And(p => programmeIds.Contains(p.Id));
            }
            var programmeGroupIds = model.ProgrammeGroupIds ?? new Guid[0];
            if (programmeGroupIds.Length == 0 && model.ProgrammeGroupId.HasValue)
            {
                programmeGroupIds = new[] { model.ProgrammeGroupId.Value };
            }
            if (programmeGroupIds.Length > 0)
            {
                programmePredicate = programmePredicate.And(p => p.ProgrammeGroupId.HasValue && programmeGroupIds.Contains(p.ProgrammeGroupId.Value));
            }

            var groupIds = model.GroupIds ?? new Guid[0];
            if (groupIds.Length > 0)
            {
                contents = contents.Where(content => !content.OUId.HasValue || groupIds.Contains(content.OUId.Value));

            }
            var channelId = model.ChannelId;
            var origin = model.Origin;

            if (channelId.HasValue)
            {
                var programmes = contentsDbContext.ProgrammeChannels.Where(c => c.ChannelId == channelId.Value).Select(c => c.ProgrammeId);
                programmePredicate = programmePredicate.And(p => programmes.Contains(p.Id));
            }
            if (programmePredicate.IsStarted)
            {
                var programmes = contentsDbContext.Programmes.Where(programmePredicate).Select(p => p.Id);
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
                else
                {
                    contents = null;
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
                        if (field.Name != "Item") // extra field of object that has indexer
                        {
                            var property = typeof(ContentEpisode).GetProperty(field.Name);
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
                            else if (model.ContentEpisode.ChangedProperties.Contains(field.Name) && !string.IsNullOrEmpty(model.ContentEpisode[field.Name]?.ToString()))
                            {

                                var matchExactly = field.CustomType.HasValue
                                    && matchExactlyTypes.Contains(field.CustomType.Value);

                                contents = contents.WhereJson(c => c.Episode.SerializedProperties, $"$.{field.Name}", model.ContentEpisode[field.Name].ToString(), matchExactly);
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

                    var matchExactly = field.CustomType.HasValue
                        && matchExactlyTypes.Contains(field.CustomType.Value);

                    if (field.CustomType == ComponentModel.FormInputType.Multiselect && (JArray.FromObject(model[field.Name]).ToObject<string[]>().Length == 0 ||
                        (JArray.FromObject(model[field.Name]).ToObject<string[]>().Length == 1 && string.IsNullOrEmpty(JArray.FromObject(model[field.Name]).ToObject<string[]>().First()))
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
                        if (field.CustomType == ComponentModel.FormInputType.Multiselect)
                        {
                            try
                            {
                                var values = JArray.FromObject(model[field.Name]).ToObject<string[]>();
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
