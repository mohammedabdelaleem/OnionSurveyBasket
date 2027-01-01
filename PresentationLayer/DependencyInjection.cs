using Microsoft.Extensions.DependencyInjection;
using PresentationLayer.Errors;

namespace PresentationLayer;

public static class DependencyInjection
{
	/// <summary>
	/// Registers the HTTP-facing pieces: controllers (from this assembly), the global exception handler,
	/// and the permission-based authorization handler/policy provider used by [HasPermission].
	/// </summary>
	public static IMvcBuilder AddPresentationServices(this IServiceCollection services)
	{
		services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
		services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

		services.AddExceptionHandler<GlobalExceptionHandler>();
		services.AddProblemDetails();

		// controllers are no longer in the startup assembly, so add this assembly as an MVC application part
		return services
			.AddControllers()
			.AddApplicationPart(typeof(DependencyInjection).Assembly);
	}
}
