using Domain.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Behaviors;

/// <summary>
/// Замінює try/catch у кожному сервісі (як в Authentification): доменні ArgumentException та нестача товару → Failure(message),
/// усе інше логується й повертається як загальна помилка.
/// </summary>
public class ExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> _logger;

    public ExceptionHandlingBehavior(ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (ArgumentException ex)
        {
            return ResponseFailure<TResponse>.Create(ex.Message);
        }
        catch (InsufficientStockException ex)
        {
            return ResponseFailure<TResponse>.Create(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while handling {Request}", typeof(TRequest).Name);
            return ResponseFailure<TResponse>.Create("Failed to process the request");
        }
    }
}
