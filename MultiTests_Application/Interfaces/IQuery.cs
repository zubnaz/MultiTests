namespace MultiTests_Application.Interfaces;

public interface IQuery<TResponse> 
    where TResponse : class;

public interface IQueryHandler<in TRequest, TResponse> 
    where TRequest : IQuery<TResponse>
    where TResponse : class
{
    Task<TResponse> Handle(TRequest query);
}
