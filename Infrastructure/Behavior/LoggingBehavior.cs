using MediatR;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Infrastructure.Behavior;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull, IRequest<TResponse>
{
    private readonly ILogger<TRequest> _logger;

    public LoggingBehavior(ILogger<TRequest> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = request.GetType().Name;

        TResponse response;

        try
        {
            _logger.LogInformation($"[{DateTime.UtcNow}] Sending request {requestName} {JsonSerializer.Serialize(request)}");
        }
        catch (Exception)
        {
            _logger.LogError($"[{DateTime.UtcNow}] Serialization error for {requestName}");
        }

        try
        {
            response = await next();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"[{DateTime.UtcNow}] An error occurred while processing request {requestName}");
            throw;
        }
        finally
        {
            _logger.LogInformation($"[{DateTime.UtcNow}] Processed request {requestName}");
        }

        return response;
    }
}