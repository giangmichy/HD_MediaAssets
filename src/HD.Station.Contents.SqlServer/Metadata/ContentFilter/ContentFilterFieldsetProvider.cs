using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Models;
using HD.Station.Metadata;
using HD.Station.Metadata.V2;
using HD.Station.Metadata.V2.Models;
using Microsoft.AspNetCore.Http;

namespace HD.Station.Contents.Metadata
{

    public class ContentFilterFieldsetProvider : FieldsetProvider<AdvanceFilterModel>
    {
       
        public ContentFilterFieldsetProvider(IEnumerable<IFieldProvider<AdvanceFilterModel>> dataProviders, IHttpContextAccessor contextAccessor)
            : base(dataProviders, contextAccessor)
        {
        }

        public override bool CanSave => false;

        protected override Task<AdvanceFilterModel> CreateAsync(AdvanceFilterModel model) => throw new NotImplementedException();
        protected override Task<AdvanceFilterModel> GetModelAsync<TEdit, TKey>(TEdit editModel, FormMode mode) => throw new NotImplementedException();
        protected override Task<bool> PopulateValueOptionsAsync(MetadataFieldRenderModel field, AdvanceFilterModel model, string culture) => Task.FromResult(false);
        protected override Task UpdateAsync(AdvanceFilterModel model) => throw new NotImplementedException();
    }
}
