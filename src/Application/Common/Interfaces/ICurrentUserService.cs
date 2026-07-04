namespace CleanArchitectureTemplate.Application.Common.Interfaces;

/// <summary>
/// ดึงข้อมูลผู้ใช้ปัจจุบันจาก HttpContext (Implement ที่ Infrastructure)
/// </summary>
public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserName { get; }
}
