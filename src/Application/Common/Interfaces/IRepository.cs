using System.Linq.Expressions;
using CleanArchitectureTemplate.Domain.Common;

namespace CleanArchitectureTemplate.Application.Common.Interfaces;

/// <summary>
/// Generic Repository interface พื้นฐาน ใช้กับทุก Entity
/// </summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    void Update(TEntity entity);
    void Remove(TEntity entity);
}
