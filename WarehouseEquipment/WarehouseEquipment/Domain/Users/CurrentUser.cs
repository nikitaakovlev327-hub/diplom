namespace Domain.Users;

public class CurrentUser
{
    public Guid Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRoleType RoleType { get; set; }
    public Guid? DepartmentId { get; set; }
}
