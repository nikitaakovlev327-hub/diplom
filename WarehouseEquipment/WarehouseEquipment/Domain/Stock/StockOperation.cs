namespace Domain.Stock;

public class StockOperation
{
    public Guid Id { get; set; }

    public string OperationNumber { get; set; } = string.Empty;

    public StockOperationType OperationType { get; set; }

    public string OperationTypeName => OperationType switch
    {
        StockOperationType.Income => "Приход",
        StockOperationType.Outcome => "Расход / выдача",
        StockOperationType.Transfer => "Перемещение",
        StockOperationType.WriteOff => "Списание",
        StockOperationType.Inventory => "Инвентаризация",
        StockOperationType.Sale => "Продажа",
        _ => "Неизвестно"
    };

    public Guid? FromWarehouseId { get; set; }
    public string? FromWarehouseName { get; set; }

    public Guid? ToWarehouseId { get; set; }
    public string? ToWarehouseName { get; set; }

    public Guid? SupplierId { get; set; }
    public string? SupplierName { get; set; }

    public Guid UserId { get; set; }
    public string? UserFullName { get; set; }

    public Guid? StockRequestId { get; set; }

    public DateTime OperationDate { get; set; }

    public string? Comment { get; set; }

    public int ItemsCount { get; set; }

    public decimal TotalQuantity { get; set; }

    public string? EquipmentItemsText { get; set; }

    public DateTime CreatedDateTime { get; set; }

    public DateTime? ModifiedDateTime { get; set; }

    public bool IsRemoved { get; set; }
}
