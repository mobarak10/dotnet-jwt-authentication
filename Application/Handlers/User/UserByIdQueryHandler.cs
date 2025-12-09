using Application.DTOs.User;
using Application.Queries;
using Application.Services.User;
using MediatR;

namespace Application.Handlers.User
{
    public class UserByIdQueryHandler(UserService service) : IRequestHandler<GetUserByIdQuery, ViewUserDto>
    {
        public async Task<ViewUserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        { 
            var user = await service.GetByIdAsync(request.userId);
            return user;
        }
    }
}
