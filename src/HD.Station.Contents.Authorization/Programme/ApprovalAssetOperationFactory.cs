using HD.Station.Contents.Data;
using HD.Station.Security;
using HD.Station.Security.Data;

namespace HD.Station.Contents.Authorization
{
    internal class ApprovalAssetOperationFactory: IResourceAssignmentOperationProvider<Programme, Users>
    {
        public Task<IEnumerable<OperationViewModel>> GetOperationsAsync<T>() where T : Users
            => Task.FromResult(new List<OperationViewModel>() { new OperationViewModel
                    {
                        Name = "ApprovalAsset",
                        Label = "ApprovalAsset"
                    }}.AsEnumerable());
    }
}
