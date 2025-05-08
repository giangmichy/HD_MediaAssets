using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using Dapper;
using HD.Data;
using HD.Workflow.Models;
using HD.Station.Security;
using Microsoft.Extensions.Logging;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Censorship
{
    public class ContentApprovalStore : StoreBase<ContentApproval, Guid>, IContentApprovalStore
    {
        ILogger _logger;
        public ContentApprovalStore(ContentsDbContext dataContext, IServiceProvider serviceProvider,
            ILogger<ContentApprovalStore> logger)
            : base(dataContext, serviceProvider)
        {
            _logger = logger;
        }
        // Replaced by IWorkflowStore.LstActivityInstanceAsync(Guid workflowId, List<Guid> lstProviderId, List<Guid> lstActivityId)
        public async Task<List<WorkflowActivityInstance>> LstActivityInstanceAsync(Guid workflowId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@workflowId", workflowId);
            return await SqlMapper.QueryAsync<WorkflowActivityInstance>(ConnectionFactory.CreateReadOnlyDbConnection(),
                "select * from [Workflow].[FN_ContentApproval_ByWorkflowId](@workflowId, null)", parameters) as List<WorkflowActivityInstance>
                ;

        }

        public async Task<WorkflowActivityInstance> GetActivityInstanceAsync(Guid workflowId, Guid activityId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@workflowId", workflowId);
            parameters.Add("@activityId", activityId);
            return await SqlMapper.QueryFirstOrDefaultAsync<WorkflowActivityInstance>(ConnectionFactory.CreateReadOnlyDbConnection(),
                "select * from [Workflow].[FN_ContentApproval_ByWorkflowId](@workflowId,@activityId)", parameters)
                ;
        }

        public async Task<List<WorkflowActivtyState>> LstActivityInstanceStateAsync(Guid activityInstanceId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", activityInstanceId);

            return (await SqlMapper.QueryAsync<WorkflowActivtyState>(ConnectionFactory.CreateReadOnlyDbConnection(),
                "select * from [Workflow].[FN_ContentApprovalStates_ByContentApprovalId](@id)", parameters) as List<WorkflowActivtyState>)
                .OrderByDescending(s => s.CreatedAt).ToList()
                ;
        }

        public async Task<OperationResult> SetActivityStateAsync(Guid workflowId, WorkflowActivityInstance activity)
        {
            try
            {
                var contentId = activity.Parameters.GetOption<Guid>("$ExternalId");
                var activityId = activity.ActivityId;
                var user = string.IsNullOrEmpty(activity.Parameters.GetOption<string>("$User")) ? activity.UserName : activity.Parameters.GetOption<string>("$User");
                var createdDate = activity.CreatedAt ?? DateTimeOffset.Now;
                var conn = ConnectionFactory.CreateDbConnection();
                {
                    await conn.ExecuteAsync(@"
						UPDATE Censorship.ContentApproval WITH (UPDLOCK, SERIALIZABLE) 
	                        SET CreatedUser = @user,
	                        Note = @note,
	                        State = @state,
	                        StateName = @stateName,
	                        ContentId = @contentId,
                            CreatedDate = @createdDate,
	                        SerializedParameters = @serializedParameters 
                        WHERE WorkflowId=@workflowId and ActivityId=@activityId;
 
                        IF @@ROWCOUNT = 0
                        BEGIN
                          INSERT into Censorship.ContentApproval
                          (
	                        ActivityId,
	                        WorkflowId,
	                        StateName,
	                        State,
	                        Note,
	                        CreatedUser,
	                        ContentId,
                            CreatedDate,
	                        SerializedParameters 
                        )
                          VALUES(@activityId, @workflowId, @stateName, @state, @note, @user, @contentId, @createdDate, @serializedParameters);
                        END

					", new
                    {
                        @user = user ?? HttpContext?.User?.GetName(),
                        @note = activity.Note,
                        @state = activity.State,
                        @stateName = activity.StateName,
                        @contentId = contentId,
                        @workflowId = workflowId,
                        @activityId = activityId,
                        @createdDate = createdDate,
                        @serializedParameters = activity.SerializedParameters
                    });

                }
                //ContentApproval ContentApproval = null;
                //_logger.LogDebug($"[ContentApprovalStore][SetActivityStateAsync] instanceId: {activity.Id}");
                //if (activity.Id != Guid.Empty)
                //{

                //    ContentApproval = await DbContext.Set<ContentApproval>()
                //        .Where(a => a.Id == activity.Id && a.WorkflowId == workflowId)
                //        .FirstOrDefaultAsync(CancellationToken);
                //}
                //_logger.LogDebug($"[ContentApprovalStore][SetActivityStateAsync] instanceId: {activity.Id}, exists: {ContentApproval!=null}");
                //if (ContentApproval == null)
                //{
                //    var approve = new ContentApproval() {
                //        ActivityId = activity.ActivityId,
                //        WorkflowId = workflowId,
                //        StateName = activity.StateName,
                //        State = activity.State,
                //        Note = activity.Note,
                //        CreatedUser = HttpContext?.User?.GetName(),
                //        ContentId = activity.Parameters.GetValueOrDefault<Guid>("$ExternalId")
                //    };

                //    var Entry = DbContext.Add(approve);
                //    await DbContext.SaveChangesAsync(CancellationToken);
                //    ContentApproval = Entry.Entity;

                //    _logger.LogDebug($"[ContentApprovalStore][Add ContentApproval] inserted Id: {ContentApproval?.Id ?? Guid.Empty}, exists: {ContentApproval != null}");
                //}
                //else
                //{
                //    ContentApproval.StateName = activity.StateName;
                //    ContentApproval.State = activity.State;
                //    ContentApproval.Note = activity.Note;
                //    ContentApproval.CreatedUser = HttpContext?.User?.GetName();

                //    await DbContext.SaveChangesAsync(CancellationToken);
                //}

                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }


        public override async Task<ContentApproval> ReadByIdAsync(Guid id)
        {

            return await DbContext.Set<ContentApproval>().AsNoTracking()
                .Where(a => a.Id == id)
                //.Include(a=>a.Workflow)
                .FirstOrDefaultAsync(CancellationToken);
        }

        public override IQueryable<ContentApproval> Query()
        {
            return base.Query()
                //.Include(a => a.Workflow)
                ;
        }

        public override Task<(OperationResult State, ContentApproval Value)> AddAsync(ContentApproval entity)
        {
            entity.CreatedUser = HttpContext?.User?.GetName();
            return base.AddAsync(entity);
            //try
            //{
            //    var entry = DbContext.Add(entity);
            //    await DbContext.SaveChangesAsync(CancellationToken);
            //    return (OperationResult.Success, entry.Entity);
            //}
            //catch (Exception ex)
            //{
            //    return (OperationResult.Failed(ex), null);
            //}
        }

        public override Task<OperationResult> UpdateAsync(ContentApproval entity)
        {
            entity.CreatedUser = HttpContext?.User?.GetName();
            return base.UpdateAsync(entity);
            //try
            //{
            //    DbContext.Update(entity);
            //    await DbContext.SaveChangesAsync(CancellationToken);
            //    return OperationResult.Success;
            //}catch(Exception ex)
            //{
            //    return OperationResult.Failed(ex);
            //}
        }

        public IQueryable<ContentApproval> GetQueryByContents(IQueryable<Content> contents)
        {
            return Query().AsNoTracking().Where(ca => contents.Select(c => c.Id).Contains(ca.ContentId.Value));
        }
    }

}
