namespace Domain.Dashboard;

public class DashboardSummary
{
    public int EquipmentCount { get; set; }

    public int SuppliersCount { get; set; }

    public int WarehousesCount { get; set; }

    public int ActiveRequestsCount { get; set; }

    public int LowBalancesCount { get; set; }

    public decimal TotalBalanceAmount { get; set; }
}
