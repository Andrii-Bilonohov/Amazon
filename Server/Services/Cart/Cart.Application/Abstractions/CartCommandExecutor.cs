using Cart.Application.DTOs;
using Cart.Domain.Abstractions;
using Cart.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using SharedKernel.Exceptions;
using SharedKernel.Responses;

namespace Cart.Application.Abstractions;

/// Спільна обробка помилок і повтор при паралельній зміні кошика.
public sealed class CartCommandExecutor(ILogger<CartCommandExecutor> logger)
{
    private const int Attempts = 3;

    public async Task<ItemResponse<CartDto>> ExecuteAsync(Func<Task<CartDto>> action)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return ItemResponse<CartDto>.Success(await action());
            }
            catch (ConcurrencyException) when (attempt < Attempts) { }
            catch (ConcurrencyException)
            {
                return ItemResponse<CartDto>.Failure("Cart was changed by another request. Try again.");
            }
            catch (CartDomainException ex)
            {
                return ItemResponse<CartDto>.Failure(ex.Message);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Cart operation failed");
                return ItemResponse<CartDto>.Failure("Cart operation failed");
            }
        }
    }
}
