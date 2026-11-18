using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace ImpressionsEcole.Application.Abstractions.Messaging;

public sealed class Dispatcher(IServiceProvider services) : IDispatcher
{
    private static readonly ConcurrentDictionary<(Type, Type), MethodInfo> Cache = new();

    public Task<TResult> Send<TResult>(ICommand<TResult> command, CancellationToken ct = default) =>
        Invoke<TResult>(typeof(ICommandHandler<,>), command, ct);

    public Task<TResult> Query<TResult>(IQuery<TResult> query, CancellationToken ct = default) =>
        Invoke<TResult>(typeof(IQueryHandler<,>), query, ct);

    private Task<TResult> Invoke<TResult>(Type openHandler, object message, CancellationToken ct)
    {
        var handlerType = openHandler.MakeGenericType(message.GetType(), typeof(TResult));
        var handler = services.GetRequiredService(handlerType);
        var handle = Cache.GetOrAdd((handlerType, typeof(TResult)), k => k.Item1.GetMethod("Handle")!);
        // DoNotWrapExceptions : un handler non async qui lève (ex. DomainException) ne doit pas
        // arriver en TargetInvocationException (sinon GestionErreurs renverrait 500 au lieu de 400).
        return (Task<TResult>)handle.Invoke(handler, BindingFlags.DoNotWrapExceptions, null, [message, ct], null)!;
    }
}
