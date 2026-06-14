using Domain.Departments;
using Domain.Services.Departments;
using Domain.Services.Users;
using Domain.Users;
using Tools;

namespace Service.Users;

public class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepository;
    private readonly IDepartmentsRepository _departmentsRepository;
    private readonly ICurrentUserService _currentUserService;

    public UsersService(
        IUsersRepository usersRepository,
        IDepartmentsRepository departmentsRepository,
        ICurrentUserService currentUserService)
    {
        _usersRepository = usersRepository;
        _departmentsRepository = departmentsRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<AppUserListItem>>> GetAllAsync()
    {
        List<AppUserListItem> users = await _usersRepository.GetAllAsync();
        return Result<List<AppUserListItem>>.Success(users);
    }

    public async Task<Result<List<Department>>> GetDepartmentsAsync()
    {
        List<Department> departments = await _departmentsRepository.GetAllAsync();
        return Result<List<Department>>.Success(departments);
    }

    public async Task<Result> SaveAsync(UserBlank blank)
    {
        if (string.IsNullOrWhiteSpace(blank.Login))
            return Result.Failure("Введите логин.");

        if (string.IsNullOrWhiteSpace(blank.FullName))
            return Result.Failure("Введите ФИО.");

        bool loginExists = await _usersRepository.LoginExistsAsync(blank.Login.Trim(), blank.Id);

        if (loginExists)
            return Result.Failure("Пользователь с таким логином уже существует.");

        bool isCreate = blank.Id is null || blank.Id == Guid.Empty;

        if (isCreate)
        {
            if (string.IsNullOrWhiteSpace(blank.Password))
                return Result.Failure("Введите пароль для нового пользователя.");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(blank.Password);
            await _usersRepository.CreateAsync(blank, passwordHash);

            return Result.Success();
        }

        await _usersRepository.UpdateAsync(blank);

        if (!string.IsNullOrWhiteSpace(blank.Password))
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(blank.Password);
            await _usersRepository.UpdatePasswordAsync(blank.Id!.Value, passwordHash);
        }

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure("Пользователь не выбран.");

        if (_currentUserService.User?.Id == id)
            return Result.Failure("Нельзя удалить текущего пользователя.");

        await _usersRepository.SoftDeleteAsync(id);

        return Result.Success();
    }
}
