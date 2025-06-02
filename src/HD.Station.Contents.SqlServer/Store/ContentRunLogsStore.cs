using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Workflow.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HD.Station.Contents.SqlServer.Stores
{
    public class ContentRunLogsStore: StoreBase<ContentRunLogs,Guid>, IContentRunLogsStore
    {
        public ContentOptions Options { get; set; }

        public ContentRunLogsStore(ContentsDbContext dbContext, IServiceProvider serviceProvider, IOptionsSnapshot<ContentOptions> options) : base(dbContext, serviceProvider)
        {
            Options = options.Value;
        }

        public async Task<IEnumerable<UserLogViewModel>> GetLogDownloadAsync(UserLogFilter filter)
        {
           
            var sql = @"select c.Name as ContentName, c.Id as ContentId,p.Name as ProgrammeName,  a.Id as AssetId, ad.UserName as [User], ad.CreatedDate as [Date], a.PackageSize as FileSize , c.Duration, m.MarkIn, m.MarkOut 
from MediaAssets.AssetDownload ad
inner join MediaAssets.Asset a on a.Id = ad.AssetId
inner join MediaAssets.MediaAsset m on m.AssetId = a.Id
inner join MediaAssets.Content c on c.Id = a.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
where a.AssetTypeId = '" + Options.AssetTypes.Final+"'";
            if (filter.FromDate.HasValue)
            {
                sql += " and ad.CreatedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ad.CreatedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and ad.UserName in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value) {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }


            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryAsync<UserLogViewModel>(sql);
            }
           
        }

        //get log upload with table MEdiaAssets.Asset
        public async Task<IEnumerable<UserLogViewModel>> GetLogUploadAsync(UserLogFilter filter)
        {
            var sql = @"select c.Name as ContentName, c.Id as ContentId,p.Name as ProgrammeName,  a.Id as AssetId, a.UploadedUser as [User], a.UploadedDate as [Date], a.PackageSize as FileSize , c.Duration, m.MarkIn, m.MarkOut
from  MediaAssets.Asset a
inner join MediaAssets.MediaAsset m on m.AssetId = a.Id
inner join MediaAssets.Content c on c.Id = a.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
where a.AssetTypeId = '" + Options.AssetTypes.Final + "'";
            if (filter.FromDate.HasValue)
            {
                sql += " and a.UploadedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and a.UploadedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and a.UploadedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryAsync<UserLogViewModel>(sql);
            }
        }
        public async Task<IEnumerable<UserLogViewModel>> GetLogActivityRunningAsync(UserLogFilter filter, List<Guid> activityIds)
        {
            var sql = @"select c.Name as ContentName, c.Id as ContentId,p.Name as ProgrammeName,  a.Id as AssetId, ca.CreatedUser as [User], ca.CreatedDate as [Date], a.PackageSize as FileSize , c.Duration, m.MarkIn, m.MarkOut
from Workflow.ActivityRunning ca
inner join MediaAssets.Content c on c.Id = ca.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
inner join MediaAssets.ContentActiveAsset caa on c.Id = caa.ContentId
inner join MediaAssets.Asset a on a.Id = caa.ActiveAssetId
inner join MediaAssets.MediaAsset m on m.AssetId = a.Id
where ca.ActivityId in (" + Utils.ParseGuidsToString(activityIds) + ") and caa.AssetTypeId = '" + Options.AssetTypes.Final + "' and ca.State = 3";
            if (filter.FromDate.HasValue)
            {
                sql += " and ca.CreatedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ca.CreatedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and ca.CreatedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryAsync<UserLogViewModel>(sql);
            }
        }


        public async Task<IEnumerable<UserLogViewModel>> GetLogCensorAsync(UserLogFilter filter, Guid activityId)
        {
            var sql = @"select c.Name as ContentName, c.Id as ContentId,p.Name as ProgrammeName,  a.Id as AssetId, ca.CreatedUser as [User], ca.CreatedDate as [Date], a.PackageSize as FileSize , c.Duration, m.MarkIn, m.MarkOut
from Censorship.ContentApproval ca
inner join MediaAssets.Content c on c.Id = ca.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
inner join MediaAssets.ContentActiveAsset caa on c.Id = caa.ContentId
inner join MediaAssets.Asset a on a.Id = caa.ActiveAssetId
inner join MediaAssets.MediaAsset m on m.AssetId = a.Id
where ca.ActivityId = '" + activityId + "' and caa.AssetTypeId = '"+ Options.AssetTypes.Final + "' and ca.State in (3,4)";
            if (filter.FromDate.HasValue)
            {
                sql += " and ca.CreatedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ca.CreatedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and ca.CreatedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryAsync<UserLogViewModel>(sql);
            }
        }

        public async Task<IEnumerable<UserLogViewModel>> GetLogRemoveAsync(UserLogFilter filter)
        {
            var sql = @"select c.Name as ContentName, c.Id as ContentId,p.Name as ProgrammeName,  a.Id as AssetId, ad.RemovedUser as [User], ad.RemovedDate as [Date], ad.PackageSize as FileSize , c.Duration, m.MarkIn, m.MarkOut
from MediaAssets.AssetDeleted ad
inner join MediaAssets.Asset a on a.Id = ad.ReferenceAssetId
inner join MediaAssets.MediaAsset m on m.AssetId = a.Id
inner join MediaAssets.Content c on c.Id = a.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
where a.AssetTypeId = '" + Options.AssetTypes.Final + "'";
            if (filter.FromDate.HasValue)
            {
                sql += " and ad.RemovedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ad.RemovedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and ad.RemovedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryAsync<UserLogViewModel>(sql);
            }
        }

        public async Task<IEnumerable<UserLogViewModel>> GetLogBroadCastAsync(UserLogFilter filter, Guid activityId)
        {
            var sql = @"select c.Name as ContentName, c.Id as ContentId,p.Name as ProgrammeName,  a.Id as AssetId, c.CreatedUser as [User], ca.CreatedDate as [Date], a.PackageSize as FileSize , c.Duration, m.MarkIn, m.MarkOut
from Jobs.BackgroundJob ca
inner join Workflow.Workflow w on w.Id = ca.WorkflowId
inner join MediaAssets.Content c on c.Id = w.ExternalId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
inner join MediaAssets.ContentActiveAsset caa on c.Id = caa.ContentId
inner join MediaAssets.Asset a on a.Id = caa.ActiveAssetId
inner join MediaAssets.MediaAsset m on m.AssetId = a.Id
where ca.ActivityId = '" + activityId + "' and caa.AssetTypeId = '" + Options.AssetTypes.Final + "' and ca.State = 3";
            if (filter.FromDate.HasValue)
            {
                sql += " and ca.CreatedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ca.CreatedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and c.CreatedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryAsync<UserLogViewModel>(sql);
            }
        }

        public async Task<int> GetCountLogDownloadAsync(UserLogFilter filter)
        {

            var sql = @"select count(*)  
from MediaAssets.AssetDownload ad
inner join MediaAssets.Asset a on a.Id = ad.AssetId
inner join MediaAssets.Content c on c.Id = a.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
where a.AssetTypeId = '" + Options.AssetTypes.Final + "'";
            if (filter.FromDate.HasValue)
            {
                sql += " and ad.CreatedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ad.CreatedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and ad.UserName in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }


            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryFirstAsync<int>(sql);
            }

        }

        //get log upload with table MEdiaAssets.Asset
        public async Task<int> GetCountLogUploadAsync(UserLogFilter filter)
        {
            var sql = @"select count(*) 
from  MediaAssets.Asset a
inner join MediaAssets.Content c on c.Id = a.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
where a.AssetTypeId = '" + Options.AssetTypes.Final + "'";
            if (filter.FromDate.HasValue)
            {
                sql += " and a.UploadedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and a.UploadedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and a.UploadedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryFirstAsync<int>(sql);
            }
        }

        public async Task<int> GetCountLogCensorAsync(UserLogFilter filter, Guid activityId)
        {
            var sql = @"select count(*) 
from Censorship.ContentApproval ca
inner join MediaAssets.Content c on c.Id = ca.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
inner join MediaAssets.ContentActiveAsset caa on c.Id = caa.ContentId
inner join MediaAssets.Asset a on a.Id = caa.ActiveAssetId
where ca.ActivityId = '" + activityId + "' and caa.AssetTypeId = '" + Options.AssetTypes.Final + "' and ca.State in (3,4)";
            if (filter.FromDate.HasValue)
            {
                sql += " and ca.CreatedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ca.CreatedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and ca.CreatedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }
            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryFirstAsync<int>(sql);
            }
        }

        public async Task<int> GetCountLogBroadCastAsync(UserLogFilter filter, Guid activityId)
        {
            var sql = @"select count(*) 
from Jobs.BackgroundJob ca
inner join Workflow.Workflow w on w.Id = ca.WorkflowId
inner join MediaAssets.Content c on c.Id = w.ExternalId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
inner join MediaAssets.ContentActiveAsset caa on c.Id = caa.ContentId
inner join MediaAssets.Asset a on a.Id = caa.ActiveAssetId
where ca.ActivityId = '" + activityId + "' and caa.AssetTypeId = '" + Options.AssetTypes.Final + "' and ca.State = 3";
            if (filter.FromDate.HasValue)
            {
                sql += " and ca.CreatedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ca.CreatedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and c.CreatedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }
            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryFirstAsync<int>(sql);
            }
        }

        public async Task<int> GetCountLogRemoveAsync(UserLogFilter filter)
        {
            var sql = @"select count(*) 
from MediaAssets.AssetDeleted ad
inner join MediaAssets.Asset a on a.Id = ad.ReferenceAssetId
inner join MediaAssets.Content c on c.Id = a.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
where a.AssetTypeId = '" + Options.AssetTypes.Final + "'";
            if (filter.FromDate.HasValue)
            {
                sql += " and ad.RemovedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ad.RemovedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and ad.RemovedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryFirstAsync<int>(sql);
            }
        }

        public async Task<int> GetCountLogActivityRunningAsync(UserLogFilter filter, List<Guid> activityIds)
        {
            var sql = @"select count(*)
from Workflow.ActivityRunning ca
inner join MediaAssets.Content c on c.Id = ca.ContentId
inner join MediaAssets.Programme p on p.Id = c.ProgrammeId
inner join MediaAssets.ProgrammeChannel pc on pc.ProgrammeId = p.Id
inner join MediaAssets.ContentActiveAsset caa on c.Id = caa.ContentId
inner join MediaAssets.Asset a on a.Id = caa.ActiveAssetId
inner join MediaAssets.MediaAsset m on m.AssetId = a.Id
where ca.ActivityId in (" + Utils.ParseGuidsToString(activityIds) + ") and caa.AssetTypeId = '" + Options.AssetTypes.Final + "' and ca.State = 3";
            if (filter.FromDate.HasValue)
            {
                sql += " and ca.CreatedDate >= '" + filter.FromDate.Value.ToString("O") + "'";
            }
            if (filter.ToDate.HasValue)
            {
                sql += " and ca.CreatedDate < '" + filter.ToDate.Value.AddDays(1).ToString("O") + "'";
            }

            if (filter.Users != null && filter.Users.Count > 0)
            {
                sql += " and ca.CreatedUser in (" + Utils.ParseToString(filter.Users) + ")";
            }

            if (filter.ProgrammeIds != null && filter.ProgrammeIds.Count > 0)
            {
                sql += " and c.ProgrammeId in (" + Utils.ParseGuidsToString(filter.ProgrammeIds) + ")";
            }

            if (filter.ProgrammeGroupIds != null && filter.ProgrammeGroupIds.Count > 0)
            {
                sql += " and p.ProgrammeGroupId in (" + Utils.ParseGuidsToString(filter.ProgrammeGroupIds) + ")";
            }
            if (filter.ChannelIds != null && filter.ChannelIds.Count > 0)
            {
                sql += " and pc.ChannelId in (" + Utils.ParseGuidsToString(filter.ChannelIds) + ")";
            }
            if (filter.Copyright.HasValue)
            {
                if (filter.Copyright.Value)
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') = 'true'";
                }
                else
                {
                    sql += " and JSON_VALUE(c.Properties,'$.CopyRight') != 'true'";
                }
            }

            using (var cnn = ConnectionFactory.CreateReadOnlyDbConnection())
            {
                return await cnn.QueryFirstAsync<int>(sql);
            }
        }
    }
}
