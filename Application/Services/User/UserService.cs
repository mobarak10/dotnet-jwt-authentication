using Application.DTOs.User;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces.User;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Services.User
{
    public class UserService(IMapper mapper, IUserRepository repository, IConfiguration configuration)
    {
        public async Task<ViewUserDto> AddAsync(UserDto user)
        {
            var product = mapper.Map<UserEntity>(user);
            await repository.AddAsync(product);
            return mapper.Map<ViewUserDto>(product);
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ViewUserDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<ViewUserDto> GetByIdAsync(int id)
        {
            return mapper.Map<ViewUserDto>(await repository.GetByIdAsync(id));
        }

        public Task<ViewUserDto> UpdateAsync(int id, UserDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<UserEntity?> GetUserByEmailAsync(string email)
        {
            return await repository.GetByEmailAsync(email);
        }

        //internal async Task<string> GenerateJwtToken(Task<UserEntity?> user)
        //{
        //    throw new NotImplementedException();
        //}

        internal async Task<string> GenerateJwtToken(UserEntity user, string role)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"])
            );

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
