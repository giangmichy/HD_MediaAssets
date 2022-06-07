using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HD.Station.Common.States;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Models;
using HD.Station.Metadata.V2;
using HD.Station.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Metadata
{
    public class MaterialStatusFieldProvider : FieldProvider<Content>
    {
        private readonly IContentStore _contentStore;
        private readonly IStateProvider _stateProvider;
        private readonly IOptionsSnapshot<AssetOptions> _assetOptionsSnapshot;
        private AssetOptions AssetOptions => _assetOptionsSnapshot.Value;
        private readonly HttpContext _httpContext;

        public MaterialStatusFieldProvider(IContentStore contentStore, IOptionsSnapshot<AssetOptions> assetOptionsSnapshot
            , IHttpContextAccessor contextAccessor
            , IServiceProvider serviceProvider
            )
        {
            _contentStore = contentStore;
            _stateProvider = serviceProvider.GetService<IStateProvider<AssetMaterialModel>>();
            _assetOptionsSnapshot = assetOptionsSnapshot;
            _httpContext = contextAccessor.HttpContext;
        }
        public override string ReferencedFieldName => "Content.MaterialStatus";

        public override bool HasCustomValue => true;

        public override bool HasValueOptions => true;

        public override async Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
        {
            if (model != null)
            {
                var value = model["MaterialStatus"];
                if (value != null)
                {
                    return new StringValues(value.ToString());
                }
            }
            return default;
        }

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        {
            await Task.CompletedTask;
            var valueOptions = new List<ValueOption>();
            if (_stateProvider != null)
            {
                var materialStatus = await _stateProvider.GetStatesAsync(nameof(AssetMaterialModel.MaterialStatus));
                if (materialStatus != null && materialStatus.Count() > 0)
                {
                    valueOptions = materialStatus.Select(a => new ValueOption { Text = a.Description, Value = a.Name }).ToList();
                }
            }
            return valueOptions;
        }

        public override async Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
        {
            if (value.Any())
            {
                var status = value.ToString();
                if (!string.IsNullOrEmpty(status)) // Request from create form
                {
                    try
                    {
                        model["MaterialStatus"] = status;
                        model["MaterialStatusLastModified"] = DateTimeOffset.Now;
                        model["MaterialStatusModifiedUser"] = _httpContext.User.GetName() ?? "System";
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
        }
    }
}
