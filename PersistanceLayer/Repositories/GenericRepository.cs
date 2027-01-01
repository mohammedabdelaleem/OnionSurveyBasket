using DomainLayer.Contracts;
using PersistanceLayer.Data;

namespace PersistanceLayer.Repositories;

public class GenericRepository<TEntity>(AppDbContext context) : IGenericRepository<TEntity> where TEntity : class
{
	private readonly DbSet<TEntity> _dbSet = context.Set<TEntity>();

	public IQueryable<TEntity> Query() => _dbSet;

	public ValueTask<TEntity?> FindAsync(object key, CancellationToken cancellationToken = default)
		=> _dbSet.FindAsync([key], cancellationToken);

	public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
		=> await _dbSet.AddAsync(entity, cancellationToken);

	public Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
		=> _dbSet.AddRangeAsync(entities, cancellationToken);

	public void Update(TEntity entity) => _dbSet.Update(entity);

	public void Remove(TEntity entity) => _dbSet.Remove(entity);
}
