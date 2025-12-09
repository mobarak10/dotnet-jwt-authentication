using Application.Commands.User;
using Application.DTOs.User;
using Application.Services.User;
using MediatR;

namespace Application.Handlers.User
{
    public class CreateUserHandler(UserService service) : IRequestHandler<CreateUserCommand, ViewUserDto>
    {
        public Task<ViewUserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            return service.AddAsync(request.User);
        }
    }
}
