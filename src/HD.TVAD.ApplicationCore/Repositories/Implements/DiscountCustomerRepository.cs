using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using HD.MediaAssets.ApplicationCore.Repositories;
using Microsoft.EntityFrameworkCore;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
	[Service(ServiceType = typeof(IDiscountCustomerRepository))]
	public class DiscountCustomerRepository : Repository<DiscountCustomer>, IDiscountCustomerRepository
	{
		public DiscountCustomerRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<DiscountCustomer> Get(Guid id)
		{
			return _context.Query<DiscountCustomer>()
				.Where(d => d.Id == id)
				.Include(c => c.Customer);
		}

		public override IQueryable<DiscountCustomer> List()
		{
			return _context.Query<DiscountCustomer>()
				.Include(c => c.Customer);
			
		}
	}
}
