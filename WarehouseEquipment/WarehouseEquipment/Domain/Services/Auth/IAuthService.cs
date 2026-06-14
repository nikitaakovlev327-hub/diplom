using Domain.Users;
using Tools;

namespace Domain.Services.Auth;

public interface IAuthService
{
    Task<Result> LoginAsync(LoginBlank blank);

    Task EnsureDefaultAdminAsync();
}
