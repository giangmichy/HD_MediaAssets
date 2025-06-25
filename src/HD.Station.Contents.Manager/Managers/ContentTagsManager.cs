using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;

namespace HD.Station.Contents.Manager
{

    public class ContentTagsManager : ManagerBase<ContentHasTags, Guid>, IContentTagsManager
    //public class ContentTagsManager
    {
        IContentTagStore _contentTagStore;
        public ContentTagsManager(IServiceProvider serviceProvider, IContentTagStore contentTagStore) : base(serviceProvider, contentTagStore)
        {
            _contentTagStore = contentTagStore;
        }
        //public ContentTagsManager(IContentTagStore contentTagStore)
        //{
        //    _contentTagStore = contentTagStore;
        //}

        public async Task<(OperationResult State, IEnumerable<HashTag> Values)> GetContentHasTagsAsync(Guid contentId)
        {
            try
            {
                var rs = await _contentTagStore.GetContentTagsAsync(contentId);
                return (OperationResult.Success, rs);
            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex), null);
            }
        }

        public async Task<(OperationResult State, IEnumerable<HashTag> Values)> GetHashTagsAsync(params string[] exclude)
        {
            try
            {
                var rs = await _contentTagStore.GetHashTagsAsync(exclude);
                return (OperationResult.Success, rs);
            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex), null);
            }
        }

        public async Task<(OperationResult State, HashTag Value)> AddIfNotExistsAsync(string tag)
        {
            try
            {
                var rs = await _contentTagStore.AddIfNotExistsAsync(tag);
                return (OperationResult.Success, rs);
            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex), null);
            }
        }

        public async Task<OperationResult> HashTagsAsync(IEnumerable<Guid> contentIds, params HashTag[] tags)
        {
            try
            {
                await _contentTagStore.HashTagsAsync(false, contentIds, tags);
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public async Task<OperationResult> SetHashTagsAsync(IEnumerable<Guid> contentIds, params HashTag[] tags)
        {
            try
            {
                await _contentTagStore.HashTagsAsync(true, contentIds, tags);
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public async Task<OperationResult> UnHashTagsAsync(bool cleanNotTagged, IEnumerable<Guid> contentIds, params HashTag[] tags)
        {
            try
            {
                await _contentTagStore.UnHashTagsAsync(cleanNotTagged, contentIds, tags);
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
    }
}
