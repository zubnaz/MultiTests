using MultiTests_Application.Interfaces;

namespace MultiTests_Presentation.Common;

public class Dispatcher : IDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    public Dispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    public async Task<TResponse> Send<TResponse>(IQuery<TResponse> request) where TResponse : class
    {
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        dynamic handler = _serviceProvider.GetService(handlerType)!;
        if (handler == null)
        {
            throw new InvalidOperationException($"No handler found for query of type {handlerType.FullName}");
        }
        return await handler.Handle((dynamic)request);
    }

    public async Task<TResponse> Send<TResponse>(ICommand<TResponse> request) where TResponse : class
    {
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        dynamic handler = _serviceProvider.GetService(handlerType)!;
        ;
        if (handler == null)
        {
            throw new InvalidOperationException($"No handler found for command of type {handlerType.FullName}");
        }
        return await handler.Handle((dynamic)request);
    }

    public async Task Send(ICommand request)
    {
        var handlerType = typeof(ICommandHandler<>).MakeGenericType(request.GetType());
        dynamic handler = _serviceProvider.GetService(handlerType)!;
        if (handler == null)
        {
            throw new InvalidOperationException($"No handler found for command of type {handlerType.FullName}");
        }
        await handler.Handle((dynamic)request);
    }
}
