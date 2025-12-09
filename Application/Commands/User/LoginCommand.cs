using Application.DTOs.User;
using MediatR;

namespace Application.Commands.User
{
    public record LoginCommand(string Email, string Password) : IRequest<LoginResult>;
}
