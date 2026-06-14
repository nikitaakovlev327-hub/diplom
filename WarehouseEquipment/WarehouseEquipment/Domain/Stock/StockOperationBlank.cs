namespace Domain.Stock;

public class StockOperationBlank
{
    public StockOperationType OperationType { get; set; }

    public Guid? FromWarehouseId { get; set; }

    public Guid? ToWarehouseId { get; set; }

    public Guid? SupplierId { get; set; }

    public Guid? StockRequestId { get; set; }

    public Guid EquipmentItemId { get; set; }

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    public string? Comment { get; set; }

    public DateTime OperationDate { get; set; } = DateTime.Now;
}
