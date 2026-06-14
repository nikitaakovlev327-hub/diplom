using Domain.Users;

namespace WarehouseEquipment.ViewModels;

public class RoleOption
{
    public UserRoleType Value { get; set; }

    public string Name { get; set; } = string.Empty;
}
