using Shared.Contracts.Votes;

namespace ServiceAbstractionLayer;

public interface IVoteService
{
	Task<Result> AddVoteAsync(int pollId, string userId, VoteRequest voteRequest, CancellationToken cancellationToken = default);
}
