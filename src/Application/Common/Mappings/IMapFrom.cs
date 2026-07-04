using AutoMapper;

namespace CleanArchitectureTemplate.Application.Common.Mappings;

/// <summary>
/// ให้ DTO implement interface นี้เพื่อให้ AutoMapper mapping profile
/// ถูก generate อัตโนมัติ โดยไม่ต้องเขียน Profile เพิ่มทุกครั้ง
/// </summary>
public interface IMapFrom<T>
{
    void Mapping(Profile profile) => profile.CreateMap(typeof(T), GetType());
}
