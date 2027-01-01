using DomainLayer.Contracts;
using PersistanceLayer.Data;

namespace PersistanceLayer.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
	private readonly AppDbContext _context = context;

	// one repository instance per entity type for the lifetime of this unit of work
	private readonly Dictionary<Type, object> _repositories = [];

	public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : class
	{
		if (!_repositories.TryGetValue(typeof(TEntity), out var repository))
		{
			repository = new GenericRepository<TEntity>(_context);
			_repositories[typeof(TEntity)] = repository;
		}

		return (IGenericRepository<TEntity>)repository;
	}

	// AppDbContext.SaveChangesAsync still fills the AuditableEntity fields (CreatedBy, UpdatedBy, ...)
	public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		=> _context.SaveChangesAsync(cancellationToken);
}
