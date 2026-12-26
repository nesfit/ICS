namespace Lecture09.Services;

#region runner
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
#endregion
