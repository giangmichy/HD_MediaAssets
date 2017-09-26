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
	[Service(ServiceType = typeof(IGetTypeService))]
	public class GetTypeService : IGetTypeService
	{
		private IBookingTypeRepository _bookingTypeRepository;
		private ISponsorTypeRepository _sponsorTypeRepository;
		private ICustomerTypeRepository _customerTypeRepository;
		private ITypeDetailRepository _typeDetailRepository;
		private IPriceTypeRepository _priceTypeRepository;
		private IRetailTypeRepository _retailTypeRepository;
		public GetTypeService(
			IBookingTypeRepository bookingTypeRepository,
			ICustomerTypeRepository customerTypeRepository,
			ITypeDetailRepository typeDetailRepository,
			ISponsorTypeRepository sponsorTypeRepository,
			IPriceTypeRepository priceTypeRepository,
			IRetailTypeRepository retailTypeRepository)
		{
			_bookingTypeRepository = bookingTypeRepository;
			_customerTypeRepository = customerTypeRepository;
			_typeDetailRepository = typeDetailRepository;
			_sponsorTypeRepository = sponsorTypeRepository;
			_priceTypeRepository = priceTypeRepository;
			_retailTypeRepository = retailTypeRepository;
		}

		public IQueryable<BookingType> GetBookingTypes()
		{
			return _bookingTypeRepository.List();
		}

		public IQueryable<CustomerType> GetCustomerTypes()
		{
			return _customerTypeRepository.List();
		}

		public IQueryable<PriceType> GetPriceTypes()
		{
			return _priceTypeRepository.List();
		}

		public IQueryable<RetailType> GetRetailTypes()
		{
			return _retailTypeRepository.List();
		}

		public IQueryable<SponsorType> GetSponsorTypes()
		{
			return _sponsorTypeRepository.List();
		}

		public IQueryable<TypeDetail> GetTypeDetails()
		{
			return _typeDetailRepository.List();
		}
	}
}
