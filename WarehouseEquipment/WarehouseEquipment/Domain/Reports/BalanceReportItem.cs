namespace Domain.Reports;

public class BalanceReportItem
{
    public string WarehouseName { get; set; } = string.Empty;

    public string? DepartmentName { get; set; }

    public string? CategoryName { get; set; }

    public string EquipmentItemName { get; set; } = string.Empty;

    public string Unit { get; set; } = "шт";

    public decimal Quantity { get; set; }

    public decimal MinQuantity { get; set; }

    public decimal Price { get; set; }

    public decimal TotalPrice => Quantity * Price;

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
}
