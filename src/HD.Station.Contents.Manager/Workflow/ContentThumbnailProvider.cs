using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HD.Workflow;
using HD.Workflow.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Workflow
{
    public class ContentThumbnailProvider : ProviderBase
    {
        public IContentsManager ContentsManager { get; set; }
        public ContentThumbnailProvider(IServiceProvider serviceProvider, IMemoryCache mc, IStateStore<DefaultProvider> stateStore) : base(serviceProvider, mc, stateStore)
        {
            ContentsManager = serviceProvider.GetService<IContentsManager>();
        }

        public override async Task UpdateActivityStateAsync(Guid workflowId, WorkflowActivityInstance activity)
        {
            try
            {
                var contentId = activity.Parameters.GetRequiredValue<Guid>("$ExternalId");
                var assetId = activity.Parameters.GetRequiredValue<Guid>("$AssetId");
                if(ContentsManager == null)
                {
                    throw new Exception("IContentsManager was not registerd");
                }
                var state = await ContentsManager.SetThumbnailAssetIdAsync(contentId, assetId);
                state.ThrowIfNotSuccess();
                activity.SetState(TaskState.Succeeded);
                activity.Note = "Updated content thumbnail";
            }catch(Exception ex)
            {
                activity.SetState(TaskState.Failed);
                activity.Note = ex.Message;
            }
            await base.UpdateActivityStateAsync(workflowId, activity);
        }
    }
}
