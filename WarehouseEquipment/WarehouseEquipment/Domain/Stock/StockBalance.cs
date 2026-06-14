namespace Domain.Stock;

public class StockBalance
{
    public Guid Id { get; set; }

    public Guid WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;

    public Guid? StorageLocationId { get; set; }
    public string? StorageLocationName { get; set; }

    public Guid EquipmentItemId { get; set; }
    public string EquipmentItemName { get; set; } = string.Empty;

    public string? DepartmentName { get; set; }
    public string? CategoryName { get; set; }

    public string Unit { get; set; } = "шт";

    public decimal Quantity { get; set; }

    public decimal MinQuantity { get; set; }

    public string StatusText
    {
        get
        {
            if (Quantity <= 0)
                return "Нет на складе";

            if (MinQuantity > 0 && Quantity <= MinQuantity)
                return "Низкий остаток";

            return "В норме";
        }
    }

    public DateTime CreatedDateTime { get; set; }

    public DateTime? ModifiedDateTime { get; set; }

    public bool IsRemoved { get; set; }
}
