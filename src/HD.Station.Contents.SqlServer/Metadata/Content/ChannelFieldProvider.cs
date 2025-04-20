using HD.Station.Metadata.V2;
using HD.Station.Contents.Data;
using HD.Station.ComponentModel;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using HD.Data;

namespace HD.Station.Contents.Metadata
{
    public class ChannelFieldProvider : FieldProvider<Content>
    {
        private ContentsDbContext _dbContext;
        private IOptionsSnapshot<ContentOptions> _contentOptionsSnapshot;
        private ContentOptions Options => _contentOptionsSnapshot.Value;
        private IStringLocalizer _localizer;

        public ChannelFieldProvider(ContentsDbContext contentsDbContext,
            IStringLocalizer<ChannelFieldProvider> localizer,
            IOptionsSnapshot<ContentOptions> contentOptionsSnapshot)
        {
            _dbContext = contentsDbContext;
            _contentOptionsSnapshot = contentOptionsSnapshot;
            _localizer = localizer;
        }
        public override string ReferencedFieldName => "Content.ChannelId";

        public override bool HasCustomValue => true;

        public override bool HasValueOptions => true;

        public override async Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
        {
            if (model != null)
            {
                var channelId = model["ChannelId"]?.ToString();
                if (channelId != null)
                {
                    return new StringValues(channelId);
                }
                var channels = await _dbContext.ProgrammeChannels.
                    Where(c => c.ProgrammeId == model.ProgrammeId)
                    .Select(c => c.ChannelId.ToString())
                    .ToArrayAsync();
                return new StringValues(channels);
            }
            return default;
        }
        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        {
            var operation = mode == FormMode.Create ? ContentOperations.Create
                : mode == FormMode.Edit ? ContentOperations.Update
                : ContentOperations.Read;
            var channelSelectItems = new List<ValueOption>()
            {
                new ValueOption { Value = "", Text = _localizer["Select a channel"] }
            };
            var channels = await _dbContext.Channels.OrderBy(c => c.Name).ToListAsync();
            var channelName = Options.ContentUIOptions.KplusChannelDefault;
            var defaultChannel = channels.Where(c => c.Name == channelName).FirstOrDefault();
            if (defaultChannel != null)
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
        public override Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
        {
            if (model != null)
            {
                var channelId = value.ToString();
                if (!string.IsNullOrEmpty(channelId))
                {
                    model["ChannelId"] = channelId;
                }
                else
                {
                    model["ChannelId"] = null;
                }
            }
            return Task.CompletedTask;
        }
    }
}
