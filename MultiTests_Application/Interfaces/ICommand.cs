namespace MultiTests_Application.Interfaces;

public interface ICommand<TResponse> 
    where TResponse : class;

public interface ICommand;

public interface ICommandHandler<in TRequest, TResponse> 
    where TRequest : ICommand<TResponse>
    where TResponse : class
{
    Task<TResponse> Handle(TRequest command);
}

public interface ICommandHandler<in TRequest>
    where TRequest : ICommand
{
    Task Handle(TRequest command);
}