namespace CookBook.Presentation.Services;

/// <summary>
/// Runs one operation of a service in its own scope, so with its own DbContext.
/// Without it all screens would share one DbContext. More in lecture 9.
/// </summary>
public class ServiceRunner<TService>(IServiceScopeFactory scopeFactory)
    where TService : notnull
{
    public async Task<TResult> RunAsync<TResult>(Func<TService, Task<TResult>> operation)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<TService>();
        return await operation(service);
    }
}
