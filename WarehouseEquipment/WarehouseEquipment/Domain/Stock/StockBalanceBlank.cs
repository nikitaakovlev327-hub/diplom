namespace Domain.Stock;

public class StockBalanceBlank
{
    public Guid? Id { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid? StorageLocationId { get; set; }

    public Guid EquipmentItemId { get; set; }

    public decimal Quantity { get; set; }
}
