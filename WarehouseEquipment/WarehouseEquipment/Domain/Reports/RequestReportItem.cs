using Domain.Stock;

namespace Domain.Reports;

public class RequestReportItem
{
    public string RequestNumber { get; set; } = string.Empty;

    public string? UserFullName { get; set; }

    public string? DepartmentName { get; set; }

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

    public string? EquipmentItemsText { get; set; }

    public decimal TotalQuantity { get; set; }

    public DateTime CreatedDateTime { get; set; }

    public string? Comment { get; set; }

    public string? RejectReason { get; set; }
}
