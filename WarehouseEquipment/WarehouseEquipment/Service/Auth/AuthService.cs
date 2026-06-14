using Domain.Services.Auth;
using Domain.Services.Users;
using Domain.Users;
using Tools;

namespace Service.Auth;

public class AuthService : IAuthService
{
    private readonly IUsersRepository _usersRepository;
    private readonly ICurrentUserService _currentUserService;

    public AuthService(
        IUsersRepository usersRepository,
        ICurrentUserService currentUserService)
    {
        _usersRepository = usersRepository;
        _currentUserService = currentUserService;
    }

    public async Task EnsureDefaultAdminAsync()
    {
        bool hasUsers = await _usersRepository.HasAnyUsersAsync();

        if (hasUsers)
            return;

        string hash = BCrypt.Net.BCrypt.HashPassword("admin");

        await _usersRepository.CreateDefaultAdminAsync(hash);
    }

    public async Task<Result> LoginAsync(LoginBlank blank)
    {
        if (string.IsNullOrWhiteSpace(blank.Login))
            return Result.Failure("Введите логин.");

        if (string.IsNullOrWhiteSpace(blank.Password))
            return Result.Failure("Введите пароль.");

        AppUser? user = await _usersRepository.GetByLoginAsync(blank.Login.Trim());

        if (user is null)
            return Result.Failure("Пользователь не найден.");

        if (user.IsBlocked)
            return Result.Failure("Пользователь заблокирован.");

        bool passwordIsValid = BCrypt.Net.BCrypt.Verify(blank.Password, user.PasswordHash);

        if (!passwordIsValid)
            return Result.Failure("Неверный пароль.");

        _currentUserService.SetUser(user);

        await _usersRepository.UpdateLastLoginAsync(user.Id);

        return Result.Success();
    }
}
