namespace DomainLayer.Contracts;

/// <summary>
/// One unit of work per HTTP request (registered as Scoped).
/// All repositories returned from it share the same DbContext, so SaveChangesAsync commits them together.
/// </summary>
public interface IUnitOfWork
{
	IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : class;

	Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
