using MultiTests_Application.Interfaces;
using MultiTests_Domain.Requests.Auth;

namespace MultiTests_Application.CQRS.Command.Register;

public record RegisterCommand(AuthRequest request) : ICommand<string>;
