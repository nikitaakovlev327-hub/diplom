using Domain.Services.Users;
using Domain.Users;

namespace Service.Users;

public class CurrentUserService : ICurrentUserService
{
    public CurrentUser? User { get; private set; }

    public bool IsAuthenticated => User is not null;

    public void SetUser(AppUser user)
    {
        User = new CurrentUser
        {
            Id = user.Id,
            Login = user.Login,
            FullName = user.FullName,
            RoleType = user.RoleType,
            DepartmentId = user.DepartmentId
        };
    }

    public void Clear()
    {
        User = null;
    }
}
