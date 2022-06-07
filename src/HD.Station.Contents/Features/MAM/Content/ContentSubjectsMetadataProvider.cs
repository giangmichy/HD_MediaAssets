namespace HD.Station.Contents.Features.MAM
{
    //public class ContentSubjectsMetadataProvider : IMetadataDataProvider
    //{
    //    IContentSubjectStore _store;
    //    ISubjectStore _subjectStore;
    //    public ContentSubjectsMetadataProvider(IContentSubjectStore store, ISubjectStore subjectStore)
    //    {
    //        _store = store;
    //        _subjectStore = subjectStore;
    //    }
    //    public async Task<StringValues> GetValueAsync(ClaimsPrincipal user, Guid externalId, StringValues defaultValue)
    //    {
    //        await Task.CompletedTask;
    //        var subjects = _store.Query().Where(cs => cs.ContentId == externalId).ToList();
    //        return new StringValues(subjects.Select(s => s.SubjectId.ToString()).ToArray());
    //    }

    //    public async Task<List<ValueOption>> LstValueOptionAsync(ClaimsPrincipal user)
    //    {
    //        await Task.CompletedTask;
    //        return _subjectStore.Query().Select(s => new ValueOption { Value = s.Id.ToString(), Text = s.Name}).ToList();
    //    }

    //    public async Task<OperationResult> SetValueAsync(ClaimsPrincipal user, Guid externalId, StringValues value, FormMode mode)
    //    {
    //        try
    //        {
    //            await _store.SetContentSubjectsAsync(externalId, value.Select(s => Guid.TryParse(s, out Guid id) ? id : Guid.Empty).Where(id => id != Guid.Empty).ToArray());
    //            return OperationResult.Success;
    //        }catch(Exception ex)
    //        {
    //            return OperationResult.Failed(ex);
    //        }
    //    }
    //}
}
