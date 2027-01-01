using Shared.Contracts.Common;
using Shared.Contracts.Questions;

namespace ServiceAbstractionLayer;

public interface IQuestionService
{
	Task<Result<PaginationList<QuestionResponse>>> GetAllAsync(int pollId, RequestFilters filters, CancellationToken cancellationToken);
	Task<Result<PaginationList<QuestionResponse>>> GetAvailableAsync(int pollId, string userId, RequestFilters filters, CancellationToken cancellationToken);
	Task<Result<QuestionResponse>> GetAsync(int pollId, int questionId, CancellationToken cancellationToken);
	Task<Result<QuestionResponse>> AddAsync(int pollId, QuestionRequest request, CancellationToken cancellationToken);
	Task<Result> UpdateAsync(int pollId, int questionId, QuestionRequest request, CancellationToken cancellationToken);
	Task<Result> ToggleStatusAsync(int pollId, int questionId, CancellationToken cancellationToken);
}
