namespace DomainLayer.Contracts;

/// <summary>
/// Generic data-access contract for one entity type (Poll, Question, ApplicationUser, IdentityRoleClaim&lt;string&gt;, ...).
/// Defined in Domain, implemented in Persistence, consumed by ServiceLayer.
/// Query() exposes IQueryable so the services can keep composing their existing LINQ queries.
/// </summary>
public interface IGenericRepository<TEntity> where TEntity : class
{
	IQueryable<TEntity> Query();

	ValueTask<TEntity?> FindAsync(object key, CancellationToken cancellationToken = default);

	Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

	Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

	void Update(TEntity entity);

	void Remove(TEntity entity);
}
