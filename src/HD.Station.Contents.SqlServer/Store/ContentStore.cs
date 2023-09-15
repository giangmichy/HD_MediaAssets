using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Dapper;
using HD;
using HD.Data;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Station.Contents.Models;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets.Models;
using HD.Station.Security;
using HD.Workflow;
using HD.Workflow.Data;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HD.Station.Security.Data;
using System.Security.Claims;
using HD.Station.Audit.Stores;
using HD.Station.Audit;

namespace HD.Station.Contents.SqlServer.Stores
{

    public class ContentStore : StoreBase<Content, Guid>, IContentStore
    {
        private ContentsDbContext _contentsDbContext;
        private IMemoryCache _cache;
        private ILogger _logger;
        private IAuditStore _auditStore;
        public ContentOptions Options { get; set; }
        StoreOptions _storeOptions;

        public ContentStore(ContentsDbContext context, IServiceProvider serviceProvider, IMemoryCache cache, ILogger<ContentStore> logger
            , IOptionsSnapshot<ContentOptions> options
            , IOptions<StoreOptions> storeOptions,
            IAuditStore auditStore
            ) : base(context, serviceProvider)
        {
            _contentsDbContext = context;
            _cache = cache;
            _logger = logger;
            Options = options.Value;
            _storeOptions = storeOptions.Value;
            _auditStore = auditStore;
        }
        private class PlayedCount2
        {
            public Guid ContentId { get; set; }
            public int PlayCount { get; set; }
        }
        public async Task<Dictionary<Guid, int>> GetRudownPlayedCountAsync(List<Guid> contentIds)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("ids", contentIds);
            var contentString = new List<string>();
            foreach (var contentId in contentIds)
            {
                contentString.Add("('" + contentId.ToString() + "')");
            }
            var par = string.Join(",", contentString);
            var query = $"Declare @ids dbo.ListId " +
                $"insert into @ids values " + par +
                $" select * from News.RundownPlayedCount(@ids)";
            try
            {
                using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
                {
                    var result = await cnn.QueryAsync<PlayedCount2>(query);
                    if (result != null)
                    {
                        return result.ToDictionary(a => a.ContentId, a => a.PlayCount);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return new Dictionary<Guid, int>();

        }
        public Task<IEnumerable<Content>> FindAllAsync(Expression<Func<Content, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public Task<Content> FindAsync(Expression<Func<Content, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public async Task<Content> FindCodeAsync(string code)
        {
            return await Query().Include(a => a.ContentSubjects).Where(a => a.Code == code).Include(a => a.ContentType).Include(a => a.Programme).FirstOrDefaultAsync();
        }

        public async Task<Content> GetAsync(Guid id)
        {
            var content = await Query().Where(a => a.Id == id).FirstOrDefaultAsync();
            //var contentAuthorize = OperationResult.Success;
            //var contentAuthorize = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Read, content);
            //contentAuthorize.ThrowIfNotSuccess();
            return content;
        }

        public async override Task<Content> GetByIdAsync(Guid id)
        {
            return await Query().Include(a => a.ContentSubjects).Where(a => a.Id == id).Include(a => a.ContentType).Include(a => a.Programme).Include(a => a.Episode).FirstOrDefaultAsync();

        }
        public override IQueryable<Content> Query()
        {

            return base.Query().Include(a => a.ContentSubjects).Include(a => a.ContentType).Include(a => a.Programme).Include(a => a.Episode);
        }
        public IQueryable<Content> GetAllPendingApprovalContents(List<Guid> activitiesId, List<Guid> programmesId)
        {
            if (activitiesId.Count == 0 || programmesId.Count == 0)
            {
                return null;
            }
            var sql = @"select distinct c.* from Workflow.Workflow wf join MediaAssets.Content c on c.Id= wf.ExternalId left join Censorship.ContentApproval ca on ca.WorkflowId=wf.Id where ca.ActivityId in (";
            sql += Utils.ParseGuidsToString(activitiesId) + ") and(ca.State = 1 or ca.State = 2)  and c.ProgrammeId in ("
                + Utils.ParseGuidsToString(programmesId) + ")";
            var result = _contentsDbContext.Contents
                .FromSqlRaw(sql);
            return result.Where(a => a.Status != MediaStatus.Removed);
        }
        public IQueryable<Content> GetAllApprovedContents(List<Guid> activitiesId, List<Guid> programmesId)
        {
            if (activitiesId.Count == 0 || programmesId.Count == 0)
            {
                return null;
            }
            var sql = @"select distinct c.* from Workflow.Workflow wf join MediaAssets.Content c on c.Id= wf.ExternalId left join Censorship.ContentApproval ca on ca.WorkflowId=wf.Id where ca.ActivityId in (";
            sql += Utils.ParseGuidsToString(activitiesId) + ") and(ca.State = 3 or ca.State = 4)  and c.ProgrammeId in ("
                + Utils.ParseGuidsToString(programmesId) + ")";
            var result = _contentsDbContext.Contents
                .FromSqlRaw(sql);
            return result.Where(a => a.Status != MediaStatus.Removed);
        }
        public IQueryable<Content> GetAllPendingUploadContents(List<Guid> activitiesId, List<Guid> programmesId)
        {
            if (activitiesId.Count == 0 || programmesId.Count == 0)
            {
                return null;
            }
            var sql = @"select distinct c.* from Workflow.Workflow wf join MediaAssets.Content c on c.Id= wf.ExternalId left join Workflow.ActivityRunning ca on ca.WorkflowId=wf.Id where ca.ActivityId in (";
            sql += Utils.ParseGuidsToString(activitiesId) + ") and(ca.State = 1 or ca.State = 2)  and c.ProgrammeId in ("
                + Utils.ParseGuidsToString(programmesId) + ")";
            var result = _contentsDbContext.Contents
                .FromSqlRaw(sql);
            return result.Where(a => a.Status != MediaStatus.Removed);
        }

        public async Task<long?> GetMaxNumberOfCodeAsync(Guid programmeId, Guid? organizationalUnitId)
        {

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryFirstOrDefaultAsync<long?>(@"
    declare @code nvarchar(250);
	select @code = Code from MediaAssets.Programme where Id=@programmeId;
	declare @len int = LEN(@code);
	if @organizationalUnitId is not null and exists (select Id from Security.Groups where Id=@organizationalUnitId)
	select @code = @code+'_'+ OUCode from Security.Groups where Id=@organizationalUnitId;
	declare @len1 int = LEN(@code);
    select IsNull(Max( cast(tbl.Code1 as bigint)),0)
	from 
		(select ProgrammeId, Code, RIGHT(Code, COALESCE(NULLIF(Patindex('%[^0-9]%', Reverse(Code)), 0) - 1, Len(Code))) as Code1
		from MediaAssets.Content 
		where (Code LIKE @code+'[_][0-9]%' or Code like @code + '[0-9]%') and Code like '%[0-9]'
		) tbl", new { programmeId, organizationalUnitId = organizationalUnitId ?? Guid.Empty });
            }

        }

        public async Task<string> GetCodeByProgrammeAsync(Guid programmeId, Guid? organizationalUnitId)
        {
            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                var fn = Options.CodeGeneratorSqlFunction ?? "FN_GenerateContentCodeByProgramme_v2";
                return await cnn.QueryFirstOrDefaultAsync<string>($"select MediaAssets.{fn}(@programmeId, @organizationalUnitId)", new { programmeId, organizationalUnitId = organizationalUnitId ?? Guid.Empty });
            }
        }
        public async override Task<(OperationResult State, Content Value)> AddAsync(Content entity)
        {
            try
            {
                var value = await DbContext.AddAsync(entity);



                await DbContext.SaveChangesAsync();
                //add log

                var audit =
                new Audit.Audit
                {
                    CurrentValues = JsonConvert.SerializeObject(value.Properties.Where(p => (p.CurrentValue != null))
                    .ToDictionary(a => a.Metadata.Name, a => a.CurrentValue)),
                    OriginalValues = "{}",
                    Database = DbContext.Database.GetDbConnection().Database,
                    App = "HD.Station",
                    Schema = _storeOptions.Schema,
                    Table = nameof(Content),
                    KeyValues = JsonConvert.SerializeObject(new Dictionary<string, object>() { { nameof(Content.Id), value.Entity.Id } }),
                    User = HttpContext?.User?.GetName(),
                    State = "Inserted",
                    DateTime = DateTimeOffset.Now
                };

                var stateAudit = await _auditStore.AddAsync(audit);

                //var description = string.Join(", ", value.Properties.Where(p => p.CurrentValue != null).Select(p => $"\"{p.Metadata.Name}\": \"{p.CurrentValue}\""));
                //var contentLog = new ContentLog
                //{
                //    ContentId = value.Entity.Id,
                //    Name = "Inserted",
                //    Description = "{" + description + "}",
                //    CreatedDate = DateTimeOffset.Now,
                //    User = entity.CreatedUser
                //};
                //await DbContext.AddAsync(contentLog);
                //await DbContext.SaveChangesAsync(CancellationToken);
                return (OperationResult.Success, value.Entity);

            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex), null);
            }
        }


        public async override Task<OperationResult> UpdateAsync(Content entity)
        {
            try
            {
                var props = entity.Properties;

                var attachedObj = DbContext.Set<Content>().Local.SingleOrDefault(o => o.Id == entity.Id);
                if (attachedObj != null)
                {
                    DbContext.Entry(attachedObj).State = EntityState.Detached;
                }
                var entry = DbContext.Entry(await DbContext.Set<Content>().FirstOrDefaultAsync(c => c.Id == entity.Id));

                entry.CurrentValues.SetValues(entity);

                entry.Property(c => c.Code).IsModified = false;
                entry.Property(c => c.CreatedDate).IsModified = false;
                entry.Property(c => c.CreatedUser).IsModified = false;
                entry.Property(c => c.OUId).IsModified = false;
                entry.Property(c => c.SerializedProperties).IsModified = false;
                entry.Reference(c => c.Episode).IsModified = false;

                var origins = new Dictionary<string, object?>();
                var currents = new Dictionary<string, object?>();
                var description = "";

                description = string.Join(", ", entry.Properties.Where(p => p.CurrentValue != p.OriginalValue && p.IsModified).Select(p => $"\"{p.Metadata.Name}\": \"{p.OriginalValue} -> {p.CurrentValue}\""));
                //foreach (var property in entry.Properties)
                //{
                //    switch (entry.State)
                //    {
                //        case EntityState.Added:
                //            description += $"{property.Metadata.Name}: null -> {property.CurrentValue};";
                //            break;
                //        case EntityState.Deleted:
                //            description += $"{property.Metadata.Name}: {property.OriginalValue} -> null;";
                //            break;
                //        case EntityState.Modified:
                //            description += $"{property.Metadata.Name}: {property.OriginalValue} -> {property.CurrentValue};";
                //            break;
                //        default: break;

                //    }
                //}

                EntityEntry<ContentEpisode> episodeEntry = null;

                if (entity.Episode != null)
                {
                    var episode = await DbContext.Set<ContentEpisode>().FirstOrDefaultAsync(c => c.Id == entity.Id);
                    episodeEntry = episode != null ? DbContext.Entry(episode) : null;
                    if (episodeEntry != null)
                    {
                        episodeEntry.CurrentValues.SetValues(entity.Episode);
                        episodeEntry.Property(c => c.RunsCount).IsModified = false;
                        if (episodeEntry.Properties.Any(p => p.CurrentValue != p.OriginalValue && p.IsModified))
                        {
                            var descriptionEpisode = string.Join(", ", episodeEntry.Properties.Where(p => p.CurrentValue != p.OriginalValue && p.IsModified).Select(p => $"\"{p.Metadata.Name}\": \"{p.OriginalValue} -> {p.CurrentValue}\""));
                            description += (", \"Episode\": { " + descriptionEpisode + " }");
                        }
                    }

                }

                //if (!entry.Properties.Any(p => p.Metadata.Name != nameof(Content.ModifiedUser) && p.IsModified && p.CurrentValue != p.OriginalValue))
                //{
                //    entry.State = EntityState.Unchanged;
                //}
                //if (!episodeEntry.Properties.Any(p => p.CurrentValue != p.OriginalValue && p.IsModified))
                //{
                //    episodeEntry.State = EntityState.Unchanged;
                //}
                var audit =
                   new Audit.Audit
                   {
                       CurrentValues = JsonConvert.SerializeObject(entry.Properties.Where(p => (p.CurrentValue != p.OriginalValue && p.IsModified) || (entity.ChangedProperties.Any() && p.Metadata.Name == nameof(Content.SerializedProperties)))
                       .ToDictionary(a => a.Metadata.Name, a => a.Metadata.Name != nameof(Content.SerializedProperties) ? a.CurrentValue : JsonConvert.SerializeObject(entity.ChangedProperties.ToDictionary(p => p, p => props[p].ToObject<object>()), Formatting.Indented))),
                       OriginalValues = JsonConvert.SerializeObject(entry.Properties.Where(p => (p.CurrentValue != p.OriginalValue && p.IsModified) || (entity.ChangedProperties.Any() && p.Metadata.Name == nameof(Content.SerializedProperties)))
                       .ToDictionary(a => a.Metadata.Name, a => a.Metadata.Name != nameof(Content.SerializedProperties) ? a.OriginalValue : JsonConvert.SerializeObject(entity.ChangedProperties.ToDictionary(p => p, p => JsonConvert.DeserializeObject<JObject>(a.OriginalValue.ToString())[p]), Formatting.Indented))),
                       Database = DbContext.Database.GetDbConnection().Database,
                       Schema = _storeOptions.Schema,
                       App = "HD.Station",
                       Table = nameof(Content),
                       KeyValues = JsonConvert.SerializeObject(new Dictionary<string, object>() { { nameof(Content.Id), entity.Id } }),
                       User = HttpContext?.User?.GetName(),
                       State = EntityState.Modified.DisplayValue(),
                       DateTime = DateTimeOffset.Now
                   };

                var stateAudit = await _auditStore.AddAsync(audit);
                if (entry.Properties.Any(p => p.Metadata.Name != nameof(Content.ModifiedUser) && p.IsModified && p.CurrentValue != p.OriginalValue)
                    || (episodeEntry != null && episodeEntry.Properties.Any(p => p.CurrentValue != p.OriginalValue && p.IsModified))
                    )
                {
                    if (_logger.IsEnabled(LogLevel.Debug))
                    {
                        _logger.LogDebug("[ContentStore][Update] Data changed MediaAssets.Content {Id} {Date} {Data}", entity.Id, DateTimeOffset.Now,
                           string.Join(", ", entry.Properties.Where(p => p.CurrentValue != p.OriginalValue && p.IsModified).Select(p => p.Metadata.Name)));
                        if (episodeEntry != null)
                        {
                            _logger.LogDebug("[ContentStore][Update] Data changed MediaAssets.ContentEpisode {Id} {Date} {Data}", entity.Id, DateTimeOffset.Now,
                               string.Join(", ", episodeEntry.Properties.Where(p => p.CurrentValue != p.OriginalValue && p.IsModified).Select(p => p.Metadata.Name)));
                        }
                    }
                    await DbContext.SaveChangesAsync();
                }

                if (entity.ChangedProperties.Any())
                {
                    var descriptionProperties = string.Join("; ", entity.ChangedProperties.ToDictionary(p => p, p => props[p].ToObject<object>()).Select(p => $"{p.Key}: {p.Value}"));
                    description += ("; SerializedProperties: { " + descriptionProperties + " }");
                    await UpdatePropertiesAsync(entity.Id, entity.ChangedProperties.ToDictionary(p => p, p => props[p].ToObject<object>()));
                }


                //var contentLog = new ContentLog
                //{
                //    ContentId= entity.Id,
                //    Name = "Modified",
                //    Description = "{" + description + "}",
                //    CreatedDate = DateTimeOffset.Now,
                //    User = entity.ModifiedUser
                //};


                //await DbContext.AddAsync(contentLog);
                await DbContext.SaveChangesAsync();



                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public async Task<OperationResult> UpdateIncludeCodeAsync(Content content)
        {
            try
            {
                DbContext.Update(content);
                await DbContext.SaveChangesAsync(CancellationToken);
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public IQueryable<Content> FilterByApproval(IQueryable<Content> query, IEnumerable<Guid> activitiesId, IEnumerable<ApprovalStatus> statuses, string user = null, IEnumerable<Guid> programmeIds = null)
        {
            var taskStates = statuses.SelectMany(s => s == ApprovalStatus.Accepted ? new TaskState[] { TaskState.Succeeded }
                : s == ApprovalStatus.Rejected ? new TaskState[] { TaskState.Failed }
                : s == ApprovalStatus.Pending ? new TaskState[] { TaskState.Pending, TaskState.Processing }
                : new TaskState[] { TaskState.Empty }
            );
            var anyUser = string.IsNullOrEmpty(user);
            var approvals = DbContext.Set<ContentApproval>().Where(ca => activitiesId.Contains(ca.ActivityId.Value)
                && taskStates.Contains(ca.State)
                && (anyUser || ca.CreatedUser == user))
                .Select(ca => ca.ContentId);
            query = query.Where(c => approvals.Contains(c.Id));
            //_logger.LogDebug("[FilterByApproval] activities = {0} & programmeIds = {1}", activitiesId != null ? activitiesId.Count() : 0, programmeIds != null ? programmeIds.Count() : 0);
            if (programmeIds != null && programmeIds.Any())
            {
                query = query.Where(a => programmeIds.Contains(a.ProgrammeId));
            }
            return query;
        }
        public IQueryable<Content> FilterByApproval(IQueryable<Content> query, IDictionary<Guid, IEnumerable<Guid>> activityProgrammes, IDictionary<Guid, IEnumerable<Guid>> activityGroups, IEnumerable<ApprovalStatus> statuses, string user = null)
        {
            var taskStates = statuses.SelectMany(s => s == ApprovalStatus.Accepted ? new TaskState[] { TaskState.Succeeded }
                : s == ApprovalStatus.Rejected ? new TaskState[] { TaskState.Failed }
                : s == ApprovalStatus.Pending ? new TaskState[] { TaskState.Pending, TaskState.Processing }
                : new TaskState[] { TaskState.Empty }
            );
            var anyUser = string.IsNullOrEmpty(user);
            var predicate = PredicateBuilder.New<Content>();

            var activityIds = activityProgrammes.Where(kvp => activityGroups.Keys.Contains(kvp.Key))
                .Select(kvp => kvp.Key);

            foreach (var activityId in activityIds)
            {
                var pIds = activityProgrammes[activityId].ToArray();
                var gIds = activityGroups[activityId].ToArray();
                //only administrator or god have dict with IEnumarable<Guid> is empty, other users must have one or more assinged claims. See IContentManager for more information
                var anyPId = !pIds.Any();
                var anyGId = !gIds.Any();

                var approvals = DbContext.Set<ContentApproval>().Where(ca => ca.ActivityId == activityId
                    && taskStates.Contains(ca.State)
                    && (anyUser || ca.CreatedUser == user))
                    .Select(ca => ca.ContentId);
                predicate = predicate.Or(c => approvals.Contains(c.Id) && (anyPId || pIds.Contains(c.ProgrammeId)) && (anyGId || !c.OUId.HasValue || gIds.Contains(c.OUId.Value)));
            }

            query = query.Where(predicate);
            return query;
        }

        public IQueryable<Content> FilterByActivity(IQueryable<Content> query, IEnumerable<Guid> activitiesId, IEnumerable<TaskState> statuses, string user = null)
        {
            var anyUser = string.IsNullOrEmpty(user);
            var activities = DbContext.Set<ActivityRunningModel>().Where(ca => activitiesId.Contains(ca.ActivityId)
                && statuses.Contains(ca.State)
                && (anyUser || ca.CreatedUser == user))
                .Select(ca => ca.ContentId);

            return query
                .Where(ca => activities.Contains(ca.Id));
        }

        public IQueryable<Content> FilterByOrgUnit(IQueryable<Content> query, IEnumerable<Guid> groupIds)
        {
            var anyGroup = groupIds == null || !groupIds.Any();
            if (anyGroup)
            {
                return query;
            }

            //var contentOrgUnit = DbContext.Set<ContentOrganizationalUnit>()
            //    .Where(co => groupIds.Contains(co.OrganizationalUnitId));
            //query = query.Where(c => contentOrgUnit.Select(co => co.ContentId).Contains(c.Id));
            //query = from c in query
            //        join p in _contentsDbContext.Programmes on c.ProgrammeId equals p.Id into programmes
            //        from programme in programmes.DefaultIfEmpty()
            //        join cs in _contentsDbContext.ContentSubjects on c.Id equals cs.ContentId into contentSubjects
            //        select Map(c, programme, contentSubjects);

            return query.Include(c => c.Group).Where(c => c.OUId.HasValue && groupIds.Contains(c.OUId.Value));
        }

        public Content Map(Content content, Programme programme, IEnumerable<ContentSubject> contentSubjects)
        {
            content.Programme = programme;
            content.ContentSubjects = contentSubjects.ToArray();
            return content;
        }

        public IQueryable<Content> FilterByProgamme(IQueryable<Content> query, IEnumerable<Guid> programmesId)
        {
            return query.Where(c => programmesId.Contains(c.ProgrammeId));
        }

        public IQueryable<Content> FilterByProgamme(IQueryable<Content> query, IQueryable<Programme> programmes)
        {

            return query.Where(c => programmes.Select(p => p.Id).Contains(c.ProgrammeId));
        }

        public IQueryable<Content> FilterByAssetType(IQueryable<Content> query, IEnumerable<Guid> assetTypesId = null, IEnumerable<Guid> exceptAssetTypesId = null)
        {
            var anyAssetType = assetTypesId == null;
            var notExcept = exceptAssetTypesId == null;
            var status = new MediaStatus[] { MediaStatus.Online, MediaStatus.Offline, MediaStatus.Processing };
            return query.Where(c => DbContext.Set<Asset>().Any(a => a.ContentId == c.Id
                && status.Contains(a.Status)
                && ((anyAssetType && a.ReferenceType != ReferenceType.UploadPart && a.ReferenceType != ReferenceType.Web)
                || (!anyAssetType && assetTypesId.Contains(a.AssetTypeId.Value)))
                && (notExcept || !exceptAssetTypesId.Contains(a.AssetTypeId.Value)))
            );
        }

        public IQueryable<Content> FilterNonAsset(IQueryable<Content> query)
        {
            return query.Where(c => !DbContext.Set<Asset>().Any(a => a.ContentId == c.Id));
        }

        public IQueryable<Content> FilterByAuthor(IQueryable<Content> query, string user)
        {
            return query.Where(c => c.CreatedUser == user);
        }
        public IQueryable<Content> FilterByAuthorWithDate(IQueryable<Content> query, string user, string startDate, string endDate, Guid? programId)
        {
            if (programId == null)
            {
                if (startDate == null)
                {
                    if (endDate == null)
                    {

                        return query.Where(c => c.CreatedUser == user && c.CreatedDate >= DateTime.Now.Date && c.CreatedDate <= DateTime.Now.AddDays(1).Date).OrderByDescending(m => m.CreatedDate).Take(20);

                    }
                    else
                    {
                        DateTime end = DateTime.Parse(endDate);
                        return query.Where(c => c.CreatedUser == user && c.CreatedDate.Date <= end.AddDays(1).Date).OrderByDescending(m => m.CreatedDate);
                    }
                }
                else
                {
                    if (endDate != null)
                    {
                        DateTime start = DateTime.Parse(startDate);
                        DateTime end = DateTime.Parse(endDate);
                        return query.Where(c => c.CreatedUser == user && c.CreatedDate.Date >= start.Date && c.CreatedDate.Date <= end.Date).OrderByDescending(m => m.CreatedDate);

                    }
                    else
                    {
                        DateTime start = DateTime.Parse(startDate);
                        return query.Where(c => c.CreatedUser == user && c.CreatedDate.Date >= start.Date).OrderByDescending(m => m.CreatedDate);

                    }
                }
            }
            else
            {
                if (startDate == null)
                {
                    if (endDate == null)
                    {
                        return query.Where(c => c.CreatedUser == user && c.ProgrammeId == programId).OrderByDescending(m => m.CreatedDate).Take(20);

                    }
                    else
                    {
                        DateTimeOffset end = DateTimeOffset.Parse(endDate);
                        return query.Where(c => c.CreatedUser == user && c.CreatedDate.Date <= end.Date && c.ProgrammeId == programId).OrderByDescending(m => m.CreatedDate);
                    }
                }
                else
                {
                    if (endDate != null)
                    {
                        DateTimeOffset start = DateTimeOffset.Parse(startDate);
                        DateTimeOffset end = DateTimeOffset.Parse(endDate);
                        return query.Where(c => c.CreatedUser == user && c.ProgrammeId == programId && c.CreatedDate.Date >= start.Date && c.CreatedDate.Date <= end.AddDays(1).Date).OrderByDescending(m => m.CreatedDate);

                    }
                    else
                    {
                        DateTimeOffset start = DateTimeOffset.Parse(startDate);
                        return query.Where(c => c.CreatedUser == user && c.ProgrammeId == programId && c.CreatedDate.Date >= start.Date).OrderByDescending(m => m.CreatedDate);

                    }
                }

            }


        }

        public async Task<IEnumerable<Activity>> GetActivitiesByProviderAsync(IEnumerable<Guid> ids)
        {
            return await DbContext.Set<Activity>().Where(a => ids.Contains(a.ActivityProviderId)).ToListAsync(CancellationToken);
        }

        public async Task<IEnumerable<Activity>> GetActivitiesByIdAsync(IEnumerable<Guid> ids)
        {
            return await DbContext.Set<Activity>().Where(a => ids.Contains(a.Id)).ToListAsync(CancellationToken);
        }

        public async Task DeletePermanentlyAsync(Guid id)
        {
            var content = await GetByIdAsync(id);
            if (content != null)
            {
                DbContext.Remove(content);
                await DbContext.SaveChangesAsync(CancellationToken);
            }
        }

        public Task UpdateRangeAsync(IEnumerable<Content> data)
        {
            DbContext.UpdateRange(data);
            return DbContext.SaveChangesAsync(CancellationToken);
        }

        //public IQueryable<Content> QueryBySyncField(string fieldName, SyncStatus syncStatus)
        //{
        //    var propertyExist = typeof(Content).GetProperty(fieldName) != null;
        //    if (propertyExist)
        //    {
        //        var conn = ConnectionFactory.CreateReadOnlyDbConnection();
        //        var query = conn.Query<Content>($"select * from {_contentsDbContext.AssetSchema}.{nameof(Content)} where {fieldName}=@syncStatus", new { syncStatus });
        //        return query.AsQueryable();
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        public IQueryable<Content> QueryContentOnly()
        {
            return DbContext.Set<Content>();
        }

        public Task<IQueryable<Content>> FilterByTextAsync(string filterText = null)
            => FilterByTextAsync(new FilterModel { SearchText = filterText });

        public Task<IQueryable<Content>> FilterByTextAsync(FilterModel filterModel)
            => FilterByTextAsync(filterModel, null);
        public async Task<IQueryable<Content>> FilterByTextAsync(FilterModel filterModel, string materialStatus)
        {
            await Task.Yield();
            var notFilter = (filterModel != null) ? string.IsNullOrEmpty(filterModel.SearchText) : true;
            IQueryable<Content> query;
            if (Options.UseFulltext)
            {
                var filterConvert = (!notFilter) ? filterModel.ToFullTextCondition() : "";
                var filterText = (!notFilter) ? $"%{filterModel.SearchText.Replace(' ', '%')}%" : null;
                query = from c in DbContext.Set<Content>().Include(a => a.Episode)
                        where notFilter
                            || EF.Functions.Contains(EF.Property<string>(c, nameof(Content.Name)), filterConvert)
                            || EF.Functions.Like(c.Name, filterText)
                            || EF.Functions.Contains(EF.Property<string>(c, nameof(Content.Description)), filterConvert)
                            || EF.Functions.Like(c.Description, filterText)
                            || EF.Functions.Like(c.Code, filterText)
                            || EF.Functions.Like(c.CreatedUser, filterText)
                            || (c.Episode != null && (EF.Functions.Like(c.Episode.ShortSummaryEN, filterText)
                                || EF.Functions.Like(c.Episode.ShortSummaryVI, filterText)
                                || EF.Functions.Like(c.Episode.SubtitleEN, filterText)
                                || EF.Functions.Like(c.Episode.SubtitleVI, filterText)
                                || EF.Functions.Like(c.Episode.SummaryEN, filterText)
                                || EF.Functions.Like(c.Episode.SummaryVI, filterText)
                                || EF.Functions.Like(c.Episode.TitleEN, filterText)
                                || EF.Functions.Like(c.Episode.TitleVI, filterText)
                                ))
                        select c;
            }
            else
            {
                var filterText = filterModel.SearchText;
                query = DbContext.Set<Content>().Include(a => a.Episode).Where(c => notFilter
                || c.Name.Contains(filterText)
                || c.Description.Contains(filterText)
                || c.Code.Contains(filterText)
                || c.CreatedUser.Contains(filterText)
                || (c.Episode != null && (c.Episode.ShortSummaryEN.Contains(filterText)
                    || c.Episode.ShortSummaryVI.Contains(filterText)
                    || c.Episode.SubtitleEN.Contains(filterText)
                    || c.Episode.SubtitleVI.Contains(filterText)
                    || c.Episode.SummaryEN.Contains(filterText)
                    || c.Episode.SummaryVI.Contains(filterText)
                    || c.Episode.TitleEN.Contains(filterText)
                    || c.Episode.TitleVI.Contains(filterText)
                    )
                    )
                );
            }
            if (!string.IsNullOrEmpty(materialStatus))
            {
                query = await FilterRequestMaterialStatusAsync(query, materialStatus);
            }
            return query;
        }

        public async Task<IQueryable<Content>> QueryWithMaterialStatusAsync(string materialStatus)
        {
            var content = await FilterRequestMaterialStatusAsync(DbContext.Set<Content>(), materialStatus);
            return content;
        }

        public async Task UpdateLiveStatusAsync(Guid id, bool isLive)
        {
            var content = await DbContext.Set<Content>().FirstOrDefaultAsync(c => c.Id == id);
            if (content != null)
            {
                content.IsLive = isLive;
                DbContext.Update(content);
                await DbContext.SaveChangesAsync(CancellationToken);
            }
            else
            {
                throw new Exception("Content not found");
            }
        }

        public async Task<IEnumerable<ContentApproval>> GetApprovalStatesByProvidersAsync(Guid id, params Guid[] providerIds)
        {
            if (!providerIds.Any()) { return null; }
            var activities = await _cache.GetOrCreateAsync(Tuple.Create("ActivitiesByProvider", providerIds.ToArray()), ActivitiesByProviderFactoryAsync);
            var activityIds = activities.Select(a => a.Id).ToArray();
            _logger.LogDebug($"[ContentStore][GetApprovalStatesByProviders] activityIds {string.Join(", ", activityIds)}");
            var result = await GetApprovalStatesAsync(id, activityIds);
            _logger.LogDebug($"[ContentStore][GetApprovalStatesByProviders] contentApprovals count: {result.Count()}");
            return result;
        }

        public async Task<IEnumerable<ContentApproval>> GetApprovalStatesAsync(Guid id, params Guid[] activityIds)
        {
            return await DbContext.Set<ContentApproval>().Where(ca => ca.ContentId == id && ca.ActivityId.HasValue && activityIds.Contains(ca.ActivityId.Value)).ToListAsync();
        }

        private async Task<IEnumerable<Activity>> ActivitiesByProviderFactoryAsync(ICacheEntry entry)
        {
            var ids = ((Tuple<string, Guid[]>)entry.Key).Item2;
            return await GetActivitiesByProviderAsync(ids);
        }

        public async Task<Content> RunCountAsync(Guid id, DateTimeOffset dateTime)
        {
            var content = await DbContext.Set<Content>().Where(c => c.Id == id).FirstOrDefaultAsync();
            if (content != null)
            {
                content.RunCount++;
                content.LastRun = dateTime;
                await DbContext.SaveChangesAsync();
            }
            return content;
        }

        public async Task<Content> SetRunCountAsync(Guid id, int count, DateTimeOffset? dateTime)
        {
            var content = await DbContext.Set<Content>().Where(c => c.Id == id).FirstOrDefaultAsync();
            if (content != null)
            {
                content.RunCount = count;
                content.LastRun = dateTime;
                await DbContext.SaveChangesAsync();

            }
            return content;
        }

        public async Task<IQueryable<Content>> FilterRequestMaterialStatusAsync(IQueryable<Content> query, string materialStatus = null)
        {
            var data = query
                .Where(s =>
                    string.IsNullOrEmpty(materialStatus) || (
                    ContentDbFunctions.IsJson(s.SerializedProperties)
                &&
                !string.IsNullOrEmpty(
                    ContentDbFunctions.JsonValue(s.SerializedProperties, "lax $.MaterialStatus")
                )
                && (string.IsNullOrEmpty(materialStatus) || ContentDbFunctions.JsonValue(s.SerializedProperties, "lax $.MaterialStatus") == materialStatus)
                ))
                ;
            return data;
        }

        public async Task<IQueryable<Content>> FilterPropertyAsync(IQueryable<Content> query, string propertyName, string propertyValue = null,
             bool exactly = true, bool includeNullValue = false)
        {
            if (!exactly && !string.IsNullOrEmpty(propertyValue))
            {
                propertyValue = $"%{propertyValue}%";
            }
            if (!includeNullValue)
            {
                var data = query
                    .Where(s =>
                        string.IsNullOrEmpty(propertyName) ||
                        (
                        ContentDbFunctions.IsJson(s.SerializedProperties) &&
                        ((string.IsNullOrEmpty(propertyValue) && ContentDbFunctions.JsonValue(s.SerializedProperties, $"lax $.{propertyName}") == propertyValue)
                         || (!string.IsNullOrEmpty(propertyValue) && exactly && (ContentDbFunctions.JsonValue(s.SerializedProperties, $"lax $.{propertyName}") == propertyValue))
                         || (!string.IsNullOrEmpty(propertyValue) && !exactly && EF.Functions.Like(ContentDbFunctions.JsonValue(s.SerializedProperties, $"lax $.{propertyName}"), propertyValue))
                         )
                    ))
                    ;
                return data;
            }
            else
            {
                var data = query
                    .Where(s =>
                        string.IsNullOrEmpty(propertyName) ||
                        (
                        ContentDbFunctions.IsJson(s.SerializedProperties) &&
                        (ContentDbFunctions.JsonValue(s.SerializedProperties, $"lax $.{propertyName}") == null)
                         || (exactly && (ContentDbFunctions.JsonValue(s.SerializedProperties, $"lax $.{propertyName}") == propertyValue)
                         || (!exactly && EF.Functions.Like(ContentDbFunctions.JsonValue(s.SerializedProperties, $"lax $.{propertyName}"), propertyValue)))
                    ))
                    ;
                return data;
            }
        }

        public async Task<OperationResult> UpdateMaterialStatusAsync(Content content, string state)
        {
            try
            {
                var contentMaterial = new ContentMaterialModel(content);
                if (contentMaterial.MaterialStatus != state)
                {
                    contentMaterial.MaterialStatus = state;
                    contentMaterial.MaterialStatusLastModified = DateTimeOffset.Now;
                    contentMaterial.MaterialStatusModifiedUser = HttpContext.User.GetName() ?? "System";
                    content.Properties = contentMaterial.Properties;
                }
                DbContext.Update(content);
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<OperationResult> UpdatePropertiesAsync(Content content)
        {
            try
            {
                DbContext.Attach(content).Property(c => c.SerializedProperties).IsModified = true;
                await DbContext.SaveChangesAsync(CancellationToken);
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> UpdatePropertiesAsync(Guid contentId, IDictionary<string, object> parameters)
        {
            try
            {
                using (var conn = ConnectionFactory.CreateDbConnection())
                {
                    if (conn.State != System.Data.ConnectionState.Open)
                    {
                        conn.Open();
                    }
                    var transaction = conn.BeginTransaction();
                    var columnName = typeof(Content).GetProperty(nameof(Content.SerializedProperties)).GetCustomAttribute<ColumnAttribute>().Name;
                    //var parameters = JsonConvert.DeserializeObject<Dictionary<string, object>>(content.SerializedProperties);
                    foreach (var kvp in parameters)
                    {
                        string value;
                        string sql = "";
                        try
                        {
                            value = kvp.Value != null && typeof(IEnumerable).IsAssignableFrom(kvp.Value.GetType())
                                ? JArray.FromObject(kvp.Value)?.ToString(Formatting.Indented)
                                : JObject.FromObject(kvp.Value)?.ToString(Formatting.Indented);
                            sql = $"Update {_storeOptions.Schema}.[{nameof(Content)}] set {columnName}=JSON_MODIFY({columnName}, '$.\"{kvp.Key}\"', JSON_QUERY(@newValue)) where Id =@id";
                        }
                        catch (Exception ex)
                        {
                            value = kvp.Value?.ToString();
                            sql = $"Update {_storeOptions.Schema}.[{nameof(Content)}] set {columnName}=JSON_MODIFY({columnName}, '$.\"{kvp.Key}\"', @newValue) where Id =@id";
                        }

                        _ = await conn.ExecuteAsync(sql, new { id = contentId, newValue = value }, transaction);
                    }
                    transaction.Commit();
                }

                //DbContext.Attach(content).Property(c => c.SerializedProperties).IsModified = true;
                //await DbContext.SaveChangesAsync(CancellationToken);


                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<IQueryable<Content>> GetContentsOfCurrentUserForComponentAsync(string user)
        {
            var contents = DbContext.Set<Content>().Where(c => c.CreatedUser == user);
            return contents;
        }

        public async Task<OperationResult> RestoreMultipleByStatusAsync(Guid[] ids)
        {
            try
            {
                if (ids != null && ids.Length > 0)
                {
                    foreach (var item in ids)
                    {
                        var content = DbContext.Set<Content>().FirstOrDefault(a => a.Id == item);
                        if (content != null && content.Status.Equals(MediaStatus.Removed))
                        {
                            content.Status = MediaStatus.Online;
                            DbContext.Update(content);
                        }
                    }
                    await DbContext.SaveChangesAsync();
                }
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<ContentArchivePackageSizeModel>> GetContentArchiveLocationPackageSizeAsync(List<Guid> contentIds, List<Guid> assetTypeIds)
        {

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                var sql = $"select a.AssetTypeId,al.StorageLocationId as ArchiveId, sum(a.PackageSize) as PackageSize from MediaAssets.Asset a inner join MediaAssets.AssetLocator al on al.AssetId = a.Id where a.ContentId in (";
                sql += Utils.ParseGuidsToString(contentIds) + ") and a.AssetTypeId in (" +
                    Utils.ParseGuidsToString(assetTypeIds) + ") group by a.AssetTypeId,al.StorageLocationId";

                return await cnn.QueryAsync<ContentArchivePackageSizeModel>(sql);
            }
        }

        public async Task<IEnumerable<ContentArchivePackageSizeModel>> GetContentArchiveTapePackageSizeAsync(List<Guid> contentIds, List<Guid> assetTypeIds)
        {

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                var sql = $"select a.AssetTypeId,al.TapeId as ArchiveId, sum(a.PackageSize) as PackageSize from MediaAssets.Asset a inner join MediaAssets.AssetLocator al on al.AssetId = a.Id where a.ContentId in (";
                sql += Utils.ParseGuidsToString(contentIds) + ") and a.AssetTypeId in (" +
                    Utils.ParseGuidsToString(assetTypeIds) + ") group by a.AssetTypeId,al.TapeId";

                return await cnn.QueryAsync<ContentArchivePackageSizeModel>(sql);
            }
        }

        public async Task<IEnumerable<ContentArchivePackageSizeModel>> GetProgrammeArchiveLocationPackageSizeAsync(List<Guid> programmeIds, List<Guid> assetTypeIds, DateTimeOffset startDate, DateTimeOffset endDate)
        {

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                var sql = $"select a.AssetTypeId,al.StorageLocationId as ArchiveId, sum(a.PackageSize) as PackageSize from MediaAssets.Asset a inner join MediaAssets.AssetLocator al on al.AssetId = a.Id where a.ContentId in ( select Id from MediaAssets.Content where ProgrammeId in (";
                sql += Utils.ParseGuidsToString(programmeIds) + ") and  BroadcastDate >= '" + startDate.ToString("yyyy-MM-dd") + "' and BroadcastDate <= '" + endDate.ToString("yyyy-MM-dd") + "' ) and a.AssetTypeId in (" +
                    Utils.ParseGuidsToString(assetTypeIds) + ") group by a.AssetTypeId,al.StorageLocationId";

                return await cnn.QueryAsync<ContentArchivePackageSizeModel>(sql);
            }
        }

        public async Task<IEnumerable<ContentArchivePackageSizeModel>> GetProgrammeArchiveTapePackageSizeAsync(List<Guid> programmeIds, List<Guid> assetTypeIds, DateTimeOffset startDate, DateTimeOffset endDate)
        {

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                var sql = $"select a.AssetTypeId,al.TapeId as ArchiveId, sum(a.PackageSize) as PackageSize from MediaAssets.Asset a inner join MediaAssets.AssetLocator al on al.AssetId = a.Id where a.ContentId in ( select Id from MediaAssets.Content where ProgrammeId in (";
                sql += Utils.ParseGuidsToString(programmeIds) + ") and  BroadcastDate >= '" + startDate.ToString("yyyy-MM-dd") + "' and BroadcastDate <= '" + endDate.ToString("yyyy-MM-dd") + "' ) and a.AssetTypeId in (" +
                     Utils.ParseGuidsToString(assetTypeIds) + ") group by a.AssetTypeId,al.TapeId";

                return await cnn.QueryAsync<ContentArchivePackageSizeModel>(sql);
            }
        }

    }
}
