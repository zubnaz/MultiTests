using MultiTests_Application.Interfaces;
using MultiTests_Domain.Requests.Auth;

namespace MultiTests_Application.CQRS.Query.Login;

public record LoginQuery(AuthRequest request) :IQuery<string>;
