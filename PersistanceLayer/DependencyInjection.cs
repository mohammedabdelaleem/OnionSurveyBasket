using DomainLayer.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PersistanceLayer.Data;
using PersistanceLayer.Repositories;

namespace PersistanceLayer;

public static class DependencyInjection
{
	/// <summary>
	/// Registers everything that knows about SQL Server / EF Core:
	/// AppDbContext, the Identity EF stores, and the IUnitOfWork implementation.
	/// </summary>
	public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
	{
		var constr = configuration.GetConnectionString("DefaultConStr") ??
			throw new InvalidOperationException("There is no Connection String For The 'DefaultConStr' Key ");

		services.AddDbContext<AppDbContext>(options =>
		{
			options.UseSqlServer(constr);
		});

		// Domain contract -> Persistence implementation (Dependency Inversion)
		services.AddScoped<IUnitOfWork, UnitOfWork>();

		services.AddIdentity<ApplicationUser, ApplicationRole>()
			.AddEntityFrameworkStores<AppDbContext>()
			.AddDefaultTokenProviders();

		return services;
	}
}
