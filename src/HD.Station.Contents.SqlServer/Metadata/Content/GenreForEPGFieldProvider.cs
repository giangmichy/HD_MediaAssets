using Microsoft.EntityFrameworkCore;
using HD.Station.Metadata.V2;
using HD.Station.Contents.Data;
using HD.Station.ComponentModel;
using Microsoft.Extensions.Primitives;
using System.Security.Claims;

namespace HD.Station.Contents.Metadata
{
    public class GenreForEPGFieldProvider : FieldProvider<Content>
    {
        public GenreForEPGFieldProvider()
        {
        }

        public override string ReferencedFieldName => "Content.ProgrammeForEPG";
        public override bool HasCustomValue => true;

        public override bool HasValueOptions => false;


        public override async Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
        {
            try
            {
                return new StringValues(model.ProgrammeId.ToString());
            }
            catch (Exception)
            {

            }
            return new StringValues(Guid.Empty.ToString());
        }

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        => throw new NotImplementedException();

        public override Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
        { return Task.FromResult(OperationResult.Success); }

    }
}
