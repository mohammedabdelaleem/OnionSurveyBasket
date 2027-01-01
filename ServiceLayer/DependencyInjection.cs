using MapsterMapper;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using ServiceLayer.Authentication;
using ServiceLayer.Mapping;
using ServiceLayer.Services;
using ServiceLayer.Settings;

namespace ServiceLayer;

public static class DependencyInjection
{
	/// <summary>
	/// Maps every Service Abstraction interface to its Service Implementation.
	/// Called once from the composition root (SurveyBasket.API/DependencyInjection.cs).
	/// </summary>
	public static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		services.AddScoped<IPollService, PollService>();
		services.AddScoped<IAuthService, AuthService>();
		services.AddScoped<IQuestionService, QuestionService>();
		services.AddScoped<IVoteService, VoteService>();
		services.AddTransient<IEmailSender, EmailService>();
		services.AddScoped<IResultService, ResultService>();
		services.AddScoped<INotificationService, NotificationService>();
		services.AddScoped<IUserService, UserService>();
		services.AddScoped<IRoleService, RoleService>();

		services.AddSingleton<IJWTProvider, JWTProvider>();

		services.AddOptions<JWTOptions>()
				.BindConfiguration(JWTOptions.SectionName)
				.ValidateDataAnnotations()
				.ValidateOnStart();

		services.AddOptions<MailSettings>()
			.BindConfiguration(nameof(MailSettings))
			.ValidateDataAnnotations()
			.ValidateOnStart();

		// Mapster: the IRegister classes (MappingConfigurations) now live in this assembly,
		// so scan it instead of the API's executing assembly.
		var mappingConfigurations = TypeAdapterConfig.GlobalSettings;
		mappingConfigurations.Scan(typeof(MappingConfigurations).Assembly);

		services.AddSingleton<IMapper>(new Mapper(mappingConfigurations));

		return services;
	}
}
