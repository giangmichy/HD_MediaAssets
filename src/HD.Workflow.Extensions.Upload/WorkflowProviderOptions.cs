using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.WebComponents.Upload
{
    public class WorkflowProviderOptions
    {
        public IEnumerable<Guid> UploadActivityProviders { get; set; } = new Guid[] { Guid.Parse("736b6d55-b0c0-e711-8458-00155d0a2e00") };
        public IEnumerable<Guid> IngestActivityProviders { get; set; } = new Guid[] { Guid.Parse("a5debb76-7899-e911-849b-00155d0a2e00") };
    }
}
