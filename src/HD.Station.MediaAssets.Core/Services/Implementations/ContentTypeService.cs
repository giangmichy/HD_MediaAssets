using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.MediaAssets.Entities;
using HD.Station.MediaAssets.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station.MediaAssets.Core.Services;


namespace HD.Station.MediaAssets.Services
{
    [Service(ServiceType = typeof(IContentTypeService))]
    public class ContentTypeService : Service<ContentType, IContentTypeRepository>, IContentTypeService
    {
        public ContentTypeService(IContentTypeRepository repository) : base(repository)
        {
        }
    }
}
