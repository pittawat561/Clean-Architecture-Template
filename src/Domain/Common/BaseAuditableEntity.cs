namespace CleanArchitectureTemplate.Domain.Common;

/// <summary>
/// Entity ที่ต้องการเก็บข้อมูล Created/Modified โดยอัตโนมัติ
/// (SaveChangesInterceptor ฝั่ง Infrastructure จะ set ค่าให้)
/// </summary>
public abstract class BaseAuditableEntity : BaseEntity
{
    public DateTime Created { get; set; }
    public string? CreatedBy { get; set; }

    public DateTime? LastModified { get; set; }
    public string? LastModifiedBy { get; set; }
}
