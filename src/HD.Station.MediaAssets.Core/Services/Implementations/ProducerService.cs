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
    [Service(ServiceType = typeof(IProducerService))]
    public class ProducerService : Service<Producer, IProducerRepository>, IProducerService
    {
        public ProducerService(IProducerRepository repository) : base(repository)
        {
        }
    }
}
