using Domain.Stock;

namespace Domain.Dashboard;

public class DashboardRecentOperation
{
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

    public DateTime OperationDate { get; set; }

    public string? FromWarehouseName { get; set; }

    public string? ToWarehouseName { get; set; }

    public string? EquipmentItemsText { get; set; }

    public decimal TotalQuantity { get; set; }

    public string? UserFullName { get; set; }
}
