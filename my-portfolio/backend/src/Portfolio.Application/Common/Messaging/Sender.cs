using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;

namespace Portfolio.Application.Common.Messaging;

public class Sender(IServiceProvider serviceProvider) : ISender
{
    private static readonly ConcurrentDictionary<Type, RequestHandlerBase> HandlerCache = new();

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var requestType = request.GetType();

        var wrapper = (RequestHandlerBase<TResponse>)HandlerCache.GetOrAdd(requestType, static type =>
        {
            var wrapperType = typeof(RequestHandlerWrapper<,>).MakeGenericType(type, typeof(TResponse));
            return (RequestHandlerBase)Activator.CreateInstance(wrapperType)!;
        });

        return wrapper.Handle(request, serviceProvider, cancellationToken);
    }

    private abstract class RequestHandlerBase;

    private abstract class RequestHandlerBase<TResponse> : RequestHandlerBase
    {
        public abstract Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider provider, CancellationToken cancellationToken);
    }

    private sealed class RequestHandlerWrapper<TRequest, TResponse> : RequestHandlerBase<TResponse>
        where TRequest : IRequest<TResponse>
    {
        public override Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider provider, CancellationToken cancellationToken)
        {
            var typedRequest = (TRequest)request;

            Task<TResponse> Handler(CancellationToken ct)
            {
                var handler = provider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
                return handler.Handle(typedRequest, ct);
            }

            RequestHandlerDelegate<TResponse> pipeline = Handler;

            foreach (var behavior in provider.GetServices<IPipelineBehavior<TRequest, TResponse>>().Reverse())
            {
                var next = pipeline;
                pipeline = ct => behavior.Handle(typedRequest, next, ct);
            }

            return pipeline(cancellationToken);
        }
    }
}
