using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets;
using HD.Station.Metadata.V2;
using Microsoft.Extensions.Primitives;

namespace HD.Station.Contents.Metadata
{
    public class DurationFieldProvider : FieldProvider<Content>
    {
        public override string ReferencedFieldName => "Content.Duration";

        public override bool HasCustomValue => true;

        public override bool HasValueOptions => false;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture) {
            return Task.FromResult(new StringValues(TimeCodeHelper.FromMiliseconds(model.Duration, FrameRateHelper.PAL).ToString()));
        }

        public override Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode) => throw new NotImplementedException();

        public override Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode) {
            if (Timecode.TryParse(value.ToString(), out var tc, FrameRateHelper.PAL)) {
                model.Duration = (long) tc.TotalMiliseconds;
            }
            else if(long.TryParse(value.ToString(), out var dur))
            {
                model.Duration = dur;
            }
            return Task.FromResult(OperationResult.Success);
        }
    }
}
