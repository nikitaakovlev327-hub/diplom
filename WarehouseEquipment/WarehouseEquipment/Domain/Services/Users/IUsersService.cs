using Domain.Departments;
using Domain.Users;
using Tools;

namespace Domain.Services.Users;

public interface IUsersService
{
    Task<Result<List<AppUserListItem>>> GetAllAsync();

    Task<Result<List<Department>>> GetDepartmentsAsync();

    Task<Result> SaveAsync(UserBlank blank);

    Task<Result> DeleteAsync(Guid id);
}
