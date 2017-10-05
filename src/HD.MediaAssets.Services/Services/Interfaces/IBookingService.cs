using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Services
{
	public interface IGetTypeService
	{
		IQueryable<BookingType> GetBookingTypes();
		IQueryable<CustomerType> GetCustomerTypes();
		IQueryable<TypeDetail> GetTypeDetails();
		IQueryable<SponsorType> GetSponsorTypes();
		IQueryable<PriceType> GetPriceTypes(); 
		IQueryable<RetailType> GetRetailTypes();
	}
}
