using System.Reflection;

namespace Application.Behaviors;

/// <summary>
/// Створює Failure(error) для будь-якої відповіді зі SharedKernel.Responses (InfoResponse, ItemResponse&lt;T&gt;, ListResponse&lt;T&gt;)
/// та PagedResponse&lt;T&gt; — без змін у SharedKernel.
/// </summary>
internal static class ResponseFailure<TResponse>
{
    private static readonly MethodInfo? Factory = typeof(TResponse).GetMethod(
        "Failure", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string) }, null);

    public static TResponse Create(string error)
    {
        if (Factory is null)
            throw new InvalidOperationException($"{typeof(TResponse).Name} must expose a static Failure(string) method.");

        return (TResponse)Factory.Invoke(null, new object[] { error })!;
    }
}
