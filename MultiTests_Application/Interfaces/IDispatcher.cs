namespace MultiTests_Application.Interfaces;

public interface IDispatcher
{
    Task<TResponse> Send<TResponse>(IQuery<TResponse> request) where TResponse : class;
    Task<TResponse> Send<TResponse>(ICommand<TResponse> request) where TResponse : class;
    Task Send(ICommand request);
}

