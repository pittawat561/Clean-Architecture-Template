namespace CleanArchitectureTemplate.Domain.Common;

/// <summary>
/// คลาสพื้นฐานของ Domain Event ทั้งหมด
/// </summary>
public abstract class BaseEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
