using Domain.Entities;

namespace Domain.Interfaces.User
{
    public interface IUserRepository : ICommonRepository<UserEntity>
    {
        Task<UserEntity> GetByEmailAsync(string email);
    }
}
