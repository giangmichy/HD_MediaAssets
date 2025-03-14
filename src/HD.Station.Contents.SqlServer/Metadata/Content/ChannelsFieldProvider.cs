using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Stores;
using Microsoft.Extensions.Primitives;
using System.Linq;
using HD.Station.Contents.Data;
using Microsoft.EntityFrameworkCore;
using HD.Station.Metadata.V2;

namespace HD.Station.Contents.Metadata
{
    public class ChannelsFieldProvider : FieldProvider<Content>
    {
        private readonly IContentChannelStore _store;
        private readonly IChannelStore _channelStore;
        public ChannelsFieldProvider(IContentChannelStore store, IChannelStore channelStore)
        {
            _store = store;
            _channelStore = channelStore;
        }

        public override string ReferencedFieldName => "Content.Channels";

        public override bool HasCustomValue => true;

        public override bool HasValueOptions => true;

        public override async Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
        {
            if (model != null)
            {
                var subjects = await _store.Query().Where(cs => cs.ContentId == model.Id).ToListAsync();
                return new StringValues(subjects.Select(s => s.ChannelId.ToString().ToUpper()).ToArray());
            }
            return default;
        }
         
        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        {
            await Task.CompletedTask;
            return _channelStore.Query().Where(a => !a.Disabled).Select(s => new ValueOption { Value = s.Id.ToString().ToUpper(), Text = s.Name }).ToList();
        }

        public override async Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
        {
            await _store.SetContentChannelsAsync(model.Id, value.Select(s => Guid.TryParse(s, out Guid id) ? id : Guid.Empty).Where(id => id != Guid.Empty).ToArray());
        }

    }
}
