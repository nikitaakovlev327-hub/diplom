namespace Domain.Equipment;

public class EquipmentItemBlank
{
    public Guid? Id { get; set; }

    public Guid DepartmentId { get; set; }

    public Guid CategoryId { get; set; }

    public Guid? SubCategoryId { get; set; }

    public Guid? ManufacturerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Model { get; set; }

    public string? Article { get; set; }

    public string? SerialNumber { get; set; }

    public string? InventoryNumber { get; set; }

    public string Unit { get; set; } = "шт";

    public decimal Price { get; set; }

    public decimal MinQuantity { get; set; }
}
