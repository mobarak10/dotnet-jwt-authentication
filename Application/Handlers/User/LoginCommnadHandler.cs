using Application.Commands.User;
using Application.DTOs.User;
using Application.Services.User;
using MediatR;

namespace Application.Handlers.User
{
    public class LoginCommnadHandler(UserService service) : IRequestHandler<LoginCommand, LoginResult>
    {
        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await service.GetUserByEmailAsync(request.Email);

            if (user == null)
                return new LoginResult(false, "User not found", null);

            if (user.Password != request.Password)
                return new LoginResult(false, "Invalid password", null);

            var token = await service.GenerateJwtToken(user, "admin");

            return new LoginResult(true, "Login success", token);
        }
    }
}
