using HD.Station.Contents.Data;

namespace HD.Station.Contents
{
    public interface IContentTagsManager
    {
        Task<(OperationResult State, IEnumerable<HashTag> Values)> GetContentHasTagsAsync(Guid contentId);
        Task<(OperationResult State, IEnumerable<HashTag> Values)> GetHashTagsAsync(params string[] exclude);
        Task<(OperationResult State, HashTag Value)> AddIfNotExistsAsync(string tag);
        Task<OperationResult> HashTagsAsync(IEnumerable<Guid> contentIds, params HashTag[] tags);
        Task<OperationResult> UnHashTagsAsync(bool cleanNotTagged, IEnumerable<Guid> contentIds, params HashTag[] tags);
    }
}

