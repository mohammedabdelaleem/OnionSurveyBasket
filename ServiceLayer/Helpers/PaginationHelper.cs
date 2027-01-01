using Shared.Abstractions;

namespace ServiceLayer.Helpers;

/// <summary>
/// Moved out of Shared.Abstractions.PaginationList because it executes EF Core queries (CountAsync/ToListAsync).
/// Shared (DTO layer) must not depend on EF Core; ServiceLayer is the layer that runs the queries.
/// </summary>
public static class PaginationHelper
{
	public static async Task<PaginationList<T>> CreateAsync<T>(IQueryable<T> source, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
	{
		int count = await source.CountAsync(cancellationToken);
		var items = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

		return new PaginationList<T>(items, pageNumber, pageSize, count);
	}
}
