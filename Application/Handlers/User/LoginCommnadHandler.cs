using Application.Commands.User;
using Application.Services.User;
using MediatR;

namespace Application.Handlers.User
{
    public class LoginCommnadHandler(UserService service) : IRequestHandler<LoginCommand, string>
    {
        public Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = service.GetUserByEmailAsync(request.Email) ?? throw new Exception("User not found");

            //if (user.Password != request.Password)
            //    throw new Exception("Invalid password");
            var role = "admin"; // This can be fetched from user data if roles are implemented

            return service.GenerateJwtToken(user.Result, role);
        }
    }
}
