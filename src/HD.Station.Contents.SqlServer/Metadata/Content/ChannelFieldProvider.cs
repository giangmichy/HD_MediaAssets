using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Metadata.V2;
using HD.Station.Contents.Data;
using HD.Station.ComponentModel;
using HD.Station.Metadata;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.Metadata
{
    public class ChannelFieldProvider : FieldProvider<Content>
    {
        private IChannelManager _channelManager;
        private IOptionsSnapshot<ContentOptions> _contentOptionsSnapshot;
        private ContentOptions Options => _contentOptionsSnapshot.Value;

        public ChannelFieldProvider(IChannelManager channelManager, IOptionsSnapshot<ContentOptions> contentOptionsSnapshot)
        {
            _channelManager = channelManager;
            _contentOptionsSnapshot = contentOptionsSnapshot;
        }
        public override string ReferencedFieldName => "Content.ChannelId";

        public override bool HasCustomValue => false;

        public override bool HasValueOptions => true;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture) => throw new NotImplementedException();
        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode) {
            var operation = mode == FormMode.Create ? ContentOperations.Create
                : mode == FormMode.Edit ? ContentOperations.Update
                : ContentOperations.Read;
            var channelSelectItems = new List<ValueOption>();
            var channels = await _channelManager.GetAllAsync().Result.OrderBy(c => c.Name).ToListAsync();
            var channelName = Options.ContentUIOptions.KplusChannelDefault;
            var defaultChannel = channels.Where(c => c.Name == channelName).FirstOrDefault();
            if(defaultChannel != null)
            {
                channels.Remove(defaultChannel);
                channels.Insert(0, defaultChannel);
            }
            if (channels.Any())
            {
                channelSelectItems.AddRange(channels.Select(a => new ValueOption { Value = a.Id.ToString(), Text = a.Name }));
            }
            return channelSelectItems;
        }
        public override Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode) => throw new NotImplementedException();
    }
}
