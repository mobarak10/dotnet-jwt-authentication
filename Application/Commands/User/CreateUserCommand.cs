using Application.DTOs.User;
using MediatR;

namespace Application.Commands.User
{
    public record CreateUserCommand(UserDto User) : IRequest<ViewUserDto>;
}
