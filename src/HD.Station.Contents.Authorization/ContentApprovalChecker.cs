using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Stores;
using HD.Workflow;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HD.Station.Contents.Authorization
{
    public class ContentApprovalChecker
    {
        private ILogger _logger;
        private ContentOptions _contentOptions;
        private IMemoryCache _memoryCache;
        private IContentStore _contentStore;

        public ContentApprovalChecker(IMemoryCache mc, IOptionsSnapshot<ContentOptions> options, ILogger<ContentApprovalChecker> logger, IContentStore contentStore)
        {
            _logger = logger;
            _contentOptions = options.Value;
            _memoryCache = mc;
            _contentStore = contentStore;
        }

        private Guid[] ApprovalProviders
        {
            get
            {
                var providers = new List<Guid>();

                if (_contentOptions?.Workflow?.MediaCensorProviders?.Any() ?? false)
                {
                    providers.AddRange(_contentOptions.Workflow.MediaCensorProviders);
                }

                if (_contentOptions?.Workflow?.NewsCensorProviders?.Any() ?? false)
                {
                    providers.AddRange(_contentOptions.Workflow.NewsCensorProviders);
                }
                return providers.ToArray();
            }
        }
        public  async Task<bool> AnyApprovedAsync(Guid id)
        {
            if (_memoryCache.TryGetValue(Tuple.Create("ContentMediaApproved", id), out bool value))
            {
                _logger.LogDebug($"[ContentApprovalChecker] found cached value {value} for {id} by providers: {string.Join(",", ApprovalProviders)}");
                return value;
            }
            else
            {
                var value1 = await AnyApprovedFactoryAsync(id);
                _memoryCache.Set(Tuple.Create("ContentMediaApproved", id), value1, TimeSpan.FromSeconds(3));
                return value1;
            }
        }
        private async Task<bool> AnyApprovedFactoryAsync(Guid id)
        {
            var providers = ApprovalProviders;
            _logger.LogDebug($"[ContentApprovalChecker] check any approved with providers: {string.Join(",", providers)}");
            if (!providers.Any())
            {
                return false;
            }
            var approvals = await _contentStore.GetApprovalStatesByProvidersAsync(id, providers.ToArray());
            _logger.LogDebug($"[ContentApprovalChecker] check any approved with providers: {string.Join(",", providers)}, approvals count: {approvals.Count()}");
            return approvals.Any(a => a.State == TaskState.Succeeded);
        }
    }
}
