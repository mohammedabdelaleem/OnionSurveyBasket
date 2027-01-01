namespace Shared.Contracts.Results;

public record VotesPerDayRespnse(
	DateOnly Date,
	int NumberOfVotes
	);
