using Domain.Entities;
using Domain.Interfaces.User;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Repositories.User
{
    public class UserRepository(AppDbContext dbContext) : IUserRepository
    {
        public async Task<UserEntity> AddAsync(UserEntity entity)
        {
            dbContext.Users.Add(entity);
            await dbContext.SaveChangesAsync();
            return entity;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<UserEntity>> GetAllAsync()
        {
            return await Task.FromResult(dbContext.Users.ToList());
        }

        public async Task<UserEntity?> GetByEmailAsync(string email)
        {
            return await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<UserEntity?> GetByIdAsync(int id)
        {
            return await dbContext.Users.FindAsync(id);
        }

        public Task<UserEntity> UpdateAsync(int id, UserEntity entity)
        {
            throw new NotImplementedException();
        }
    }
}
