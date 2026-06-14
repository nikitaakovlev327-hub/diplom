using Domain.Dashboard;
using Domain.Services.Dashboard;
using Tools;

namespace Service.Dashboard.Repository;

public class DashboardRepository : IDashboardRepository
{
    public async Task<DashboardSummary> GetSummaryAsync()
    {
        DashboardSummary summary = new()
        {
            EquipmentCount = await MainConnector.GetAsync<int>("""
                SELECT COUNT(1)
                FROM dbo.EquipmentItems
                WHERE IsRemoved = 0;
                """),

            SuppliersCount = await MainConnector.GetAsync<int>("""
                SELECT COUNT(1)
                FROM dbo.Suppliers
                WHERE IsRemoved = 0;
                """),

            WarehousesCount = await MainConnector.GetAsync<int>("""
                SELECT COUNT(1)
                FROM dbo.Warehouses
                WHERE IsRemoved = 0;
                """),

            ActiveRequestsCount = await MainConnector.GetAsync<int>("""
                SELECT COUNT(1)
                FROM dbo.StockRequests
                WHERE IsRemoved = 0
                  AND StatusType IN (2, 3);
                """),

            LowBalancesCount = await MainConnector.GetAsync<int>("""
                SELECT COUNT(1)
                FROM dbo.StockBalances sb
                INNER JOIN dbo.EquipmentItems e ON e.Id = sb.EquipmentItemId
                WHERE sb.IsRemoved = 0
                  AND e.IsRemoved = 0
                  AND (
                        sb.Quantity <= 0
                        OR (e.MinQuantity > 0 AND sb.Quantity <= e.MinQuantity)
                      );
                """),

            TotalBalanceAmount = await MainConnector.GetAsync<decimal>("""
                SELECT ISNULL(SUM(sb.Quantity * e.Price), 0)
                FROM dbo.StockBalances sb
                INNER JOIN dbo.EquipmentItems e ON e.Id = sb.EquipmentItemId
                WHERE sb.IsRemoved = 0
                  AND e.IsRemoved = 0;
                """)
        };

        return summary;
    }

    public async Task<List<DashboardRecentOperation>> GetRecentOperationsAsync()
    {
        const string sql = """
            SELECT TOP 10
                o.OperationNumber,
                o.OperationType,
                o.OperationDate,
                fw.Name AS FromWarehouseName,
                tw.Name AS ToWarehouseName,
                STRING_AGG(CONCAT(e.Name, N' x', CONVERT(NVARCHAR(50), oi.Quantity)), N', ') AS EquipmentItemsText,
                ISNULL(SUM(oi.Quantity), 0) AS TotalQuantity,
                u.FullName AS UserFullName
            FROM dbo.StockOperations o
            LEFT JOIN dbo.Warehouses fw ON fw.Id = o.FromWarehouseId
            LEFT JOIN dbo.Warehouses tw ON tw.Id = o.ToWarehouseId
            INNER JOIN dbo.AppUsers u ON u.Id = o.UserId
            LEFT JOIN dbo.StockOperationItems oi ON oi.StockOperationId = o.Id AND oi.IsRemoved = 0
            LEFT JOIN dbo.EquipmentItems e ON e.Id = oi.EquipmentItemId
            WHERE o.IsRemoved = 0
            GROUP BY
                o.OperationNumber,
                o.OperationType,
                o.OperationDate,
                fw.Name,
                tw.Name,
                u.FullName
            ORDER BY o.OperationDate DESC;
            """;

        return await MainConnector.GetListAsync<DashboardRecentOperation>(sql);
    }
}
