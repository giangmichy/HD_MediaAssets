using HD.Localization;
using HD.TVAD.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HD.TVAD.Web.Infrastructure
{
	public static class DbContextConfigure
	{
		public static void AddDbContexts(this IServiceCollection services, IConfigurationRoot configuration)
		{

			// Add framework services.
			services.AddDbContext<HDAdDbContext>(options =>
				options.UseSqlServer(configuration.GetConnectionString("HDAdConnection")));

			services.AddDbContext<LocalizationDbContext>(options =>
				options.UseSqlServer(configuration.GetConnectionString("LocalizationConnection")));

			services.AddDbContext<Entities.Context.TVAdContext>(options =>
				options.UseSqlServer(configuration.GetConnectionString("HDAdConnection")));

			services.AddScoped<IDataContext, HDAdDbContext>(service => service.GetRequiredService<HDAdDbContext>());

		}
	}
}
