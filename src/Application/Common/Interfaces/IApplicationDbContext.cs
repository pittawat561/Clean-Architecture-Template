using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureTemplate.Application.Common.Interfaces;

/// <summary>
/// Abstraction ของ DbContext ที่ Application layer มองเห็น
/// เพิ่ม DbSet<TEntity> ของ Entity ใหม่ที่นี่เวลาทำโปรเจกต์จริง
/// </summary>
public interface IApplicationDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
