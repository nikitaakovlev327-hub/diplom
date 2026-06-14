namespace Domain.Users;

public class UserBlank
{
    public Guid? Id { get; set; }

    public string Login { get; set; } = string.Empty;
    public string? Password { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }

    public UserRoleType RoleType { get; set; }
    public Guid? DepartmentId { get; set; }

    public bool IsBlocked { get; set; }
}
