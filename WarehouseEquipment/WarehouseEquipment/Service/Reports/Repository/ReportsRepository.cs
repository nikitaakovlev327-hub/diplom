using Dapper;
using Domain.Reports;
using Domain.Services.Reports;
using Tools;

namespace Service.Reports.Repository;

public class ReportsRepository : IReportsRepository
{
    public async Task<List<BalanceReportItem>> GetBalancesAsync()
    {
        const string sql = """
            SELECT
                w.Name AS WarehouseName,
                d.Name AS DepartmentName,
                c.Name AS CategoryName,
                e.Name AS EquipmentItemName,
                e.Unit,
                sb.Quantity,
                e.MinQuantity,
                e.Price
            FROM dbo.StockBalances sb
            INNER JOIN dbo.Warehouses w ON w.Id = sb.WarehouseId
            INNER JOIN dbo.EquipmentItems e ON e.Id = sb.EquipmentItemId
            INNER JOIN dbo.Departments d ON d.Id = e.DepartmentId
            INNER JOIN dbo.Categories c ON c.Id = e.CategoryId
            WHERE sb.IsRemoved = 0
              AND w.IsRemoved = 0
              AND e.IsRemoved = 0
            ORDER BY w.Name, d.Name, c.Name, e.Name;
            """;

        return await MainConnector.GetListAsync<BalanceReportItem>(sql);
    }

    public async Task<List<BalanceReportItem>> GetLowBalancesAsync()
    {
        const string sql = """
            SELECT
                w.Name AS WarehouseName,
                d.Name AS DepartmentName,
                c.Name AS CategoryName,
                e.Name AS EquipmentItemName,
                e.Unit,
                sb.Quantity,
                e.MinQuantity,
                e.Price
            FROM dbo.StockBalances sb
            INNER JOIN dbo.Warehouses w ON w.Id = sb.WarehouseId
            INNER JOIN dbo.EquipmentItems e ON e.Id = sb.EquipmentItemId
            INNER JOIN dbo.Departments d ON d.Id = e.DepartmentId
            INNER JOIN dbo.Categories c ON c.Id = e.CategoryId
            WHERE sb.IsRemoved = 0
              AND w.IsRemoved = 0
              AND e.IsRemoved = 0
              AND (
                    sb.Quantity <= 0
                    OR (e.MinQuantity > 0 AND sb.Quantity <= e.MinQuantity)
                  )
            ORDER BY w.Name, e.Name;
            """;

        return await MainConnector.GetListAsync<BalanceReportItem>(sql);
    }

    public async Task<List<OperationReportItem>> GetOperationsAsync(DateTime dateFrom, DateTime dateTo)
    {
        const string sql = """
            SELECT
                o.OperationNumber,
                o.OperationType,
                o.OperationDate,
                fw.Name AS FromWarehouseName,
                tw.Name AS ToWarehouseName,
                s.Name AS SupplierName,
                u.FullName AS UserFullName,
                STRING_AGG(CONCAT(e.Name, N' x', CONVERT(NVARCHAR(50), oi.Quantity)), N', ') AS EquipmentItemsText,
                ISNULL(SUM(oi.Quantity), 0) AS TotalQuantity,
                ISNULL(SUM(oi.Quantity * oi.Price), 0) AS TotalAmount
            FROM dbo.StockOperations o
            LEFT JOIN dbo.Warehouses fw ON fw.Id = o.FromWarehouseId
            LEFT JOIN dbo.Warehouses tw ON tw.Id = o.ToWarehouseId
            LEFT JOIN dbo.Suppliers s ON s.Id = o.SupplierId
            INNER JOIN dbo.AppUsers u ON u.Id = o.UserId
            LEFT JOIN dbo.StockOperationItems oi ON oi.StockOperationId = o.Id AND oi.IsRemoved = 0
            LEFT JOIN dbo.EquipmentItems e ON e.Id = oi.EquipmentItemId
            WHERE o.IsRemoved = 0
              AND o.OperationDate >= @DateFrom
              AND o.OperationDate < DATEADD(DAY, 1, @DateTo)
            GROUP BY
                o.OperationNumber,
                o.OperationType,
                o.OperationDate,
                fw.Name,
                tw.Name,
                s.Name,
                u.FullName
            ORDER BY o.OperationDate DESC;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@DateFrom", dateFrom.Date);
        parameters.Add("@DateTo", dateTo.Date);

        return await MainConnector.GetListAsync<OperationReportItem>(sql, parameters);
    }

    public async Task<List<RequestReportItem>> GetRequestsAsync(DateTime dateFrom, DateTime dateTo)
    {
        const string sql = """
            SELECT
                r.RequestNumber,
                u.FullName AS UserFullName,
                d.Name AS DepartmentName,
                w.Name AS WarehouseName,
                r.StatusType,
                STRING_AGG(CONCAT(e.Name, N' x', CONVERT(NVARCHAR(50), ri.Quantity)), N', ') AS EquipmentItemsText,
                ISNULL(SUM(ri.Quantity), 0) AS TotalQuantity,
                r.CreatedDateTime,
                r.Comment,
                r.RejectReason
            FROM dbo.StockRequests r
            INNER JOIN dbo.AppUsers u ON u.Id = r.UserId
            INNER JOIN dbo.Departments d ON d.Id = r.DepartmentId
            LEFT JOIN dbo.Warehouses w ON w.Id = r.WarehouseId
            LEFT JOIN dbo.StockRequestItems ri ON ri.StockRequestId = r.Id AND ri.IsRemoved = 0
            LEFT JOIN dbo.EquipmentItems e ON e.Id = ri.EquipmentItemId
            WHERE r.IsRemoved = 0
              AND r.CreatedDateTime >= @DateFrom
              AND r.CreatedDateTime < DATEADD(DAY, 1, @DateTo)
            GROUP BY
                r.RequestNumber,
                u.FullName,
                d.Name,
                w.Name,
                r.StatusType,
                r.CreatedDateTime,
                r.Comment,
                r.RejectReason
            ORDER BY r.CreatedDateTime DESC;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@DateFrom", dateFrom.Date);
        parameters.Add("@DateTo", dateTo.Date);

        return await MainConnector.GetListAsync<RequestReportItem>(sql, parameters);
    }
}
