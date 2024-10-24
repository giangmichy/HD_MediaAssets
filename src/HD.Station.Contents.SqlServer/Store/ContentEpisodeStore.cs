using HD.Data;
using HD.Station.Contents.Data;
using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Contents.Stores;
using Dapper;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Newtonsoft.Json;
using HD.Station.MediaAssets;
using Microsoft.Extensions.Options;
using HD.Station.Security;
using Juice.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Juice.Audit.Domain.DataAuditAggregate;

namespace HD.Station.Contents.SqlServer.Stores
{
    public class ContentEpisodeStore : StoreBase<ContentEpisode, Guid>, IContentEpisodeStore
    {
        private ContentsDbContext _contentsDbContext;
        StoreOptions _storeOptions;
        public ContentEpisodeStore(ContentsDbContext dbContext, IServiceProvider serviceProvider, IOptions<StoreOptions> storeOptions) : base(dbContext, serviceProvider)
        {
            _storeOptions = storeOptions.Value;
            _contentsDbContext = dbContext;
        }

        public async override Task<OperationResult> UpdateAsync(ContentEpisode entity)
        {
            try
            {
                var currentProps = entity.Properties;

                var attachedObj = DbContext.Set<ContentEpisode>().Local.SingleOrDefault(o => o.Id == entity.Id);
                if (attachedObj != null)
                {
                    DbContext.Entry(attachedObj).State = EntityState.Detached;
                }
                var entry = DbContext.Entry(await DbContext.Set<ContentEpisode>().FirstOrDefaultAsync(c => c.Id == entity.Id));

                var originalProps = entry.Entity.Properties;

                if (entry != null)
                {
                    entry.CurrentValues.SetValues(entity);
                    entry.Property(c => c.SerializedProperties).IsModified = false;
                    entry.Reference(c => c.Content).IsModified = false;
                    var changedProperties = entity.ChangedProperties.Where(p => GetPropertyValue(originalProps[p]) != GetPropertyValue(currentProps[p]));
                    if (changedProperties.Any())
                    { 
                        var auditContextAccessor = ServiceProvider.GetService<IAuditContextAccessor>();

                        if (auditContextAccessor?.AuditContext != null)
                        {
                            var originalValues = changedProperties.ToDictionary(p => p, p => GetPropertyValue(originalProps[p]));
                            var currentValues = changedProperties.ToDictionary(p => p, p => GetPropertyValue(currentProps[p]));
                            auditContextAccessor.AuditContext?.AuditEntries.Add(new DataAudit(
                                HttpContext.User.GetName(),
                                DateTimeOffset.UtcNow,
                                "Properties Modified",
                                DbContext.Database.GetDbConnection().Database,
                                "MediaAssets",
                                "ContentEpisode",
                                JsonConvert.SerializeObject(new { entity.Id }),
                                JsonConvert.SerializeObject(new { OriginalValues = originalValues, CurrentValues = currentValues }),
                                auditContextAccessor.AuditContext?.AccessRecord?.TraceId
                            ));
                        }
                        var changes = changedProperties.ToDictionary(p => p, p => (object)currentProps[p]);
                        await UpdatePropertiesAsync(entity.Id, changes);
                    }

                    await DbContext.SaveChangesAsync();
                }
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        private string GetPropertyValue(object value)
        {
            if(value == null)
            {
                return null;
            }
            if (value.ToString().ToLower() == "true")
            {
                return "True";
            }
            else if (value.ToString().ToLower() == "false")
            {
                return "False";
            }
            return JsonConvert.SerializeObject(value);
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
                    var columnName = typeof(ContentEpisode).GetProperty(nameof(ContentEpisode.SerializedProperties)).GetCustomAttribute<ColumnAttribute>().Name;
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
                            sql = $"Update {_storeOptions.Schema}.[{nameof(ContentEpisode)}] set {columnName}=JSON_MODIFY({columnName}, '$.\"{kvp.Key}\"', JSON_QUERY(@newValue)) where Id =@id";
                        }
                        catch (Exception ex)
                        {
                            value = kvp.Value?.ToString();
                            sql = $"Update {_storeOptions.Schema}.[{nameof(ContentEpisode)}] set {columnName}=JSON_MODIFY({columnName}, '$.\"{kvp.Key}\"', @newValue) where Id =@id";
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
    }
}
