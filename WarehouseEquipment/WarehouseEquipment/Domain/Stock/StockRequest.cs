namespace Domain.Stock;

public class StockRequest
{
    public Guid Id { get; set; }

    public string RequestNumber { get; set; } = string.Empty;

    public Guid UserId { get; set; }
    public string? UserFullName { get; set; }

    public Guid DepartmentId { get; set; }
    public string? DepartmentName { get; set; }

    public Guid? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }

    public StockRequestStatusType StatusType { get; set; }

    public string StatusName => StatusType switch
    {
        StockRequestStatusType.Draft => "Черновик",
        StockRequestStatusType.Sent => "Отправлена",
        StockRequestStatusType.Approved => "Одобрена",
        StockRequestStatusType.Rejected => "Отклонена",
        StockRequestStatusType.Completed => "Выполнена",
        StockRequestStatusType.Cancelled => "Отменена",
        _ => "Неизвестно"
    };

    public string? Comment { get; set; }

    public string? RejectReason { get; set; }

    public int ItemsCount { get; set; }

    public decimal TotalQuantity { get; set; }

    public string? EquipmentItemsText { get; set; }

    public DateTime CreatedDateTime { get; set; }

    public DateTime? ModifiedDateTime { get; set; }

    public bool IsRemoved { get; set; }
}
