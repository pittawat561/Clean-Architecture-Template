using MediatR.Pipeline;
using Microsoft.Extensions.Logging;

namespace CleanArchitectureTemplate.Application.Common.Behaviours;

/// <summary>
/// Log ทุก Request ที่เข้ามาก่อนถึง Handler (สำหรับ debug/audit)
/// </summary>
public class LoggingBehaviour<TRequest> : IRequestPreProcessor<TRequest> where TRequest : notnull
{
    private readonly ILogger<TRequest> _logger;

    public LoggingBehaviour(ILogger<TRequest> logger)
    {
        _logger = logger;
    }

    public Task Process(TRequest request, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        _logger.LogInformation("Handling {RequestName} {@Request}", requestName, request);
        return Task.CompletedTask;
    }
}
