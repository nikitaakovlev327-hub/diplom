using Domain.Departments;
using Domain.Users;

namespace Domain.Services.Users;

public interface IUsersRepository
{
    Task<AppUser?> GetByLoginAsync(string login);

    Task<bool> HasAnyUsersAsync();

    Task CreateDefaultAdminAsync(string passwordHash);

    Task UpdateLastLoginAsync(Guid userId);

    Task<List<AppUserListItem>> GetAllAsync();

    Task<bool> LoginExistsAsync(string login, Guid? excludeUserId);

    Task<Guid> CreateAsync(UserBlank blank, string passwordHash);

    Task UpdateAsync(UserBlank blank);

    Task UpdatePasswordAsync(Guid userId, string passwordHash);

    Task SoftDeleteAsync(Guid id);
}
