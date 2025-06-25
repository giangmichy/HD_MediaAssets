using HD.Data;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Stores
{
    public interface IContentTagStore : IStore<ContentHasTags, Guid>
    {
        Task<HashTag> AddIfNotExistsAsync(string tag);
        Task<IEnumerable<HashTag>> GetContentTagsAsync(Guid content);
        Task<IEnumerable<HashTag>> GetHashTagsAsync(params string[] exclude);
        Task RemoveHashTagsAsync(params string[] tags);
        Task HashTagsAsync(bool isSetMode, IEnumerable<Guid> contents, params HashTag[] tags);
        Task UnHashTagsAsync(bool removeIfNotTagged, IEnumerable<Guid> contents, params HashTag[] tags);
    }

}
