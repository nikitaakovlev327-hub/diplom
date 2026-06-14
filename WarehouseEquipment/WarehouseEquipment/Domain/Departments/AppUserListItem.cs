using Domain.Users;

namespace Domain.Departments;

public class AppUserListItem
{
    public Guid Id { get; set; }

    public string Login { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }
    public string? Phone { get; set; }

    public UserRoleType RoleType { get; set; }
    public string RoleName => RoleType switch
    {
        UserRoleType.Administrator => "Администратор",
        UserRoleType.Director => "Директор",
        UserRoleType.DeputyDirector => "Заместитель директора",
        UserRoleType.WarehouseWorker => "Работник склада",
        UserRoleType.Seller => "Продавец",
        UserRoleType.User => "Пользователь",
        _ => "Пользователь"
    };

    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }

    public bool IsBlocked { get; set; }

    public DateTime CreatedDateTime { get; set; }
    public DateTime? LastLoginDateTime { get; set; }
}
