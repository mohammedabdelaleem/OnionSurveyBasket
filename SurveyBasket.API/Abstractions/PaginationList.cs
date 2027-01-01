namespace Shared.Abstractions;

public class PaginationList<T>(List<T> items, int pageNumber, int pageSize, int count)
{
	public List<T> Items { get; private set; } = items;
	public int PageNumber { get; private set; } = pageNumber;
	public int TotalPages { get; private set; } = (int)Math.Ceiling(count / (double)pageSize);
	public bool HasPreviousPage => PageNumber > 1;
	public bool HasNextPage => PageNumber < TotalPages;

	// the EF Core based CreateAsync(IQueryable) moved to ServiceLayer.Helpers.PaginationHelper

	// for cachig problem at available questions 
	public static PaginationList<T> Create(IEnumerable<T> source, int pageNumber, int pageSize)
	{
		var count = source.Count();
		var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

		return new PaginationList<T>(items, pageNumber, pageSize, count);
	}

}
