namespace CleanArchitectureTemplate.Domain.Common;

/// <summary>
/// คลาสพื้นฐานสำหรับ Entity ทุกตัวใน Domain
/// ให้ Entity ใหม่ inherit จากคลาสนี้เสมอ
/// </summary>
public abstract class BaseEntity<TId>
{
    public TId Id { get; protected set; } = default!;

    private readonly List<BaseEvent> _domainEvents = new();

    /// <summary>
    /// Domain Events ที่ยังไม่ถูก dispatch (ใช้กับ MediatR ได้)
    /// </summary>
    public IReadOnlyCollection<BaseEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(BaseEvent domainEvent) => _domainEvents.Add(domainEvent);

    protected void RemoveDomainEvent(BaseEvent domainEvent) => _domainEvents.Remove(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}

/// <summary>
/// BaseEntity แบบ default ใช้ Guid เป็น Primary Key
/// </summary>
public abstract class BaseEntity : BaseEntity<Guid>
{
    protected BaseEntity()
    {
        Id = Guid.NewGuid();
    }
}
