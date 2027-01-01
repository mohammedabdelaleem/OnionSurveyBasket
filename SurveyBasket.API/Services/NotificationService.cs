
using Microsoft.AspNetCore.Identity.UI.Services;

namespace ServiceLayer.Services;

public class NotificationService(
	IUnitOfWork unitOfWork,
	UserManager<ApplicationUser> userManager,
	IHttpContextAccessor httpContextAccessor,
	IEmailSender emailSender) : INotificationService
{
	private readonly IUnitOfWork _unitOfWork = unitOfWork;
	private readonly UserManager<ApplicationUser> _userManager = userManager;
	private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
	private readonly IEmailSender _emailSender = emailSender;

	public async Task SendNewPollsNotification(int? pollId = null)
	{
		IEnumerable<Poll> polls = [];

		if (pollId.HasValue)
		{
			var poll = await _unitOfWork.GetRepository<Poll>().Query().SingleOrDefaultAsync(p => p.Id == pollId && p.IsPublished);
			polls = [poll!];
		}
		else
		{
			polls = await _unitOfWork.GetRepository<Poll>().Query()
				.Where(p =>
					p.IsPublished &&
					p.StartsAt == DateOnly.FromDateTime(DateTime.UtcNow))
				.AsNoTracking()
				.ToListAsync();
		}

		var users = await _userManager.GetUsersInRoleAsync(DefaultRoles.Member);


		// foreach availabel poll we have 
		// send notification for this poll to all users in the system 
		// hey users , this poll is availabe today for voting 


		var origin = _httpContextAccessor.HttpContext?.Request.Headers.Origin;

		foreach (var poll in polls)
		{
			foreach (var user in users)
			{
				// prepare placeholders
				var placeholders = new Dictionary<string, string>()
				{
					{"{{name}}", user.FirstName },
					{"{{pollTill}}", poll.Title },
					{"{{endDate}}",poll.EndsAt.ToString("dd/MM/yyyy") },
					{"{{url}}",$"{origin}/polls/start/{poll.Id}"  }
				};

				// generate body
				var body = EmailBodyBuilder.GenerateEmailBody("PollNotification", placeholders);

				// send email
				await _emailSender.SendEmailAsync(user.Email!, $"🔦 Survey Basket : New Poll - {poll.Title}", body);
			}
		}

	}
}
