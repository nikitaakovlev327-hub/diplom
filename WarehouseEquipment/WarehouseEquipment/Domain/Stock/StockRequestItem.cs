namespace Domain.Stock;

public class StockRequestItem
{
    public Guid Id { get; set; }

    public Guid StockRequestId { get; set; }

    public Guid EquipmentItemId { get; set; }

    public string EquipmentItemName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedDateTime { get; set; }

    public DateTime? ModifiedDateTime { get; set; }

    public bool IsRemoved { get; set; }
}
