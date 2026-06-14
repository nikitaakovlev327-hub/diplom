using Domain.Users;

namespace Domain.Services.Users;

public interface ICurrentUserService
{
    CurrentUser? User { get; }

    bool IsAuthenticated { get; }

    void SetUser(AppUser user);

    void Clear();
}
