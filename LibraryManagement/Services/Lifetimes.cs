namespace LibraryManagement.Services;

public abstract class ServiceInstance
{
    public Guid Id { get; } = Guid.NewGuid();
}

public sealed class SingletonInstance : ServiceInstance { }
public sealed class ScopedInstance : ServiceInstance { }
public sealed class TransientInstance : ServiceInstance { }

public sealed record LifetimeResult(string Name, bool SameInScope, bool SameAcrossScopes);

public static class LifetimeDemo
{
    public static LifetimeResult[] Compare(IServiceScopeFactory scopes)
    {
        using var left = scopes.CreateScope();
        using var right = scopes.CreateScope();
        return [
            Compare<SingletonInstance>("Singleton", left, right),
            Compare<ScopedInstance>("Scoped", left, right),
            Compare<TransientInstance>("Transient", left, right)
        ];
    }

    private static LifetimeResult Compare<T>(string name, IServiceScope left, IServiceScope right)
        where T : ServiceInstance
    {
        var first = left.ServiceProvider.GetRequiredService<T>().Id;
        return new(name, first == left.ServiceProvider.GetRequiredService<T>().Id,
            first == right.ServiceProvider.GetRequiredService<T>().Id);
    }
}
