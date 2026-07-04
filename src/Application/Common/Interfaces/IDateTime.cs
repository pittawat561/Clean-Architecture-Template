namespace CleanArchitectureTemplate.Application.Common.Interfaces;

/// <summary>
/// Abstraction ของเวลาปัจจุบัน ช่วยให้ Unit Test เขียนได้ง่ายขึ้น
/// </summary>
public interface IDateTime
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}
