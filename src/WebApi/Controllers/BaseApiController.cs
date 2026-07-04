using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureTemplate.WebApi.Controllers;

/// <summary>
/// Controller พื้นฐาน ให้ Controller ของ Feature ใหม่ inherit จากตัวนี้
/// จะได้ ISender (MediatR) มาใช้ยิง Command/Query ได้เลย
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    private ISender? _mediator;

    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();
}
