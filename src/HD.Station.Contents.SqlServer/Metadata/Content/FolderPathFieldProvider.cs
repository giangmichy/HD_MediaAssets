using Microsoft.EntityFrameworkCore;
using HD.Station.Metadata.V2;
using HD.Station.Contents.Data;
using HD.Station.ComponentModel;
using Microsoft.Extensions.Primitives;
using System.Security.Claims;

namespace HD.Station.Contents.Metadata
{
    public class FolderPathFieldProvider : FieldProvider<Content>
    {
        private IProgrammeManager _programmeManager;
        public FolderPathFieldProvider(IProgrammeManager programmeManager)
        {
            _programmeManager = programmeManager;
        }

        public override string ReferencedFieldName => "Content.FolderPath";
        public override bool HasCustomValue => true;

        public override bool HasValueOptions => false;


        public override async Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
        {
            try
            {
                var programme = await _programmeManager.GetByIdAsync(model.ProgrammeId);
                if (programme.EditItem != null)
                {
                    return new StringValues($"{programme.EditItem.Code}/{model.CreatedDate.ToString("yyyy_MM")}");
                }
                return new StringValues("");
            }
            catch (Exception)
            {

            }
            return new StringValues("");
        }

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        => throw new NotImplementedException();

        public override Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
            => throw new NotImplementedException();

    }
}
