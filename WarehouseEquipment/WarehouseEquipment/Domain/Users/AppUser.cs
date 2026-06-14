namespace Domain.Users;

public class AppUser
{
    public Guid Id { get; set; }

    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }

    public UserRoleType RoleType { get; set; }
    public Guid? DepartmentId { get; set; }

    public bool IsBlocked { get; set; }

    public DateTime CreatedDateTime { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public DateTime? LastLoginDateTime { get; set; }
    public DateTime? PasswordChangedDateTime { get; set; }

    public bool IsRemoved { get; set; }
}
