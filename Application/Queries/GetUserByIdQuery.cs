using Application.DTOs.User;
using MediatR;

namespace Application.Queries
{
    public record GetUserByIdQuery(int userId) : IRequest<ViewUserDto>;
}
