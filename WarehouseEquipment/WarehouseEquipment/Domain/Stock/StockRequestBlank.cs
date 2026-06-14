namespace Domain.Stock;

public class StockRequestBlank
{
    public Guid DepartmentId { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid EquipmentItemId { get; set; }

    public decimal Quantity { get; set; }

    public string? Comment { get; set; }

    public string? ItemComment { get; set; }
}
