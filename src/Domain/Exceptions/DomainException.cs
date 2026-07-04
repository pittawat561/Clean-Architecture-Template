namespace CleanArchitectureTemplate.Domain.Exceptions;

/// <summary>
/// ใช้ throw เมื่อ Business Rule ของ Domain ถูกละเมิด
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
