using System;
using System.Collections.Generic;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;

namespace HD.MediaAssets.Web.Services
{
	[Service(ServiceType = typeof(ICustomerService))]
	public class CustomerService : Service<Customer, ICustomerRepository>, ICustomerService
	{
		public CustomerService(ICustomerRepository repository) : base(repository)
		{
		}
	}
}
