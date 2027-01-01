using Shared.Contracts.Results;

namespace ServiceAbstractionLayer;

public interface IResultService
{
	Task<Result<PollVotesResponse>> GetPollVotesAsync(int pollId, CancellationToken cancellationToken = default);
	Task<Result<IEnumerable<VotesPerDayRespnse>>> GetVotesPerDayAsync(int pollId, CancellationToken cancellationToken = default);


	Task<Result<IEnumerable<VotesPerQuestionResponse>>> GetVotesPerQuestionAsync(int pollId, CancellationToken cancellationToken = default);
}