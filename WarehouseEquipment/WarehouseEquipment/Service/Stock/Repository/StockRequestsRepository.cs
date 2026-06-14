using Dapper;
using Domain.Services.Stock;
using Domain.Stock;
using Tools;

namespace Service.Stock.Repository;

public class StockRequestsRepository : IStockRequestsRepository
{
    public async Task<List<StockRequest>> GetAllAsync()
    {
        const string sql = """
            SELECT
                r.Id,
                r.RequestNumber,
                r.UserId,
                u.FullName AS UserFullName,
                r.DepartmentId,
                d.Name AS DepartmentName,
                r.WarehouseId,
                w.Name AS WarehouseName,
                r.StatusType,
                r.Comment,
                r.RejectReason,
                COUNT(ri.Id) AS ItemsCount,
                ISNULL(SUM(ri.Quantity), 0) AS TotalQuantity,
                STRING_AGG(CONCAT(e.Name, N' x', CONVERT(NVARCHAR(50), ri.Quantity)), N', ') AS EquipmentItemsText,
                r.CreatedDateTime,
                r.ModifiedDateTime,
                r.IsRemoved
            FROM dbo.StockRequests r
            INNER JOIN dbo.AppUsers u ON u.Id = r.UserId
            INNER JOIN dbo.Departments d ON d.Id = r.DepartmentId
            LEFT JOIN dbo.Warehouses w ON w.Id = r.WarehouseId
            LEFT JOIN dbo.StockRequestItems ri ON ri.StockRequestId = r.Id AND ri.IsRemoved = 0
            LEFT JOIN dbo.EquipmentItems e ON e.Id = ri.EquipmentItemId
            WHERE r.IsRemoved = 0
            GROUP BY
                r.Id,
                r.RequestNumber,
                r.UserId,
                u.FullName,
                r.DepartmentId,
                d.Name,
                r.WarehouseId,
                w.Name,
                r.StatusType,
                r.Comment,
                r.RejectReason,
                r.CreatedDateTime,
                r.ModifiedDateTime,
                r.IsRemoved
            ORDER BY r.CreatedDateTime DESC;
            """;

        return await MainConnector.GetListAsync<StockRequest>(sql);
    }

    public async Task<StockRequest?> GetByIdAsync(Guid id)
    {
        const string sql = """
            SELECT
                r.Id,
                r.RequestNumber,
                r.UserId,
                u.FullName AS UserFullName,
                r.DepartmentId,
                d.Name AS DepartmentName,
                r.WarehouseId,
                w.Name AS WarehouseName,
                r.StatusType,
                r.Comment,
                r.RejectReason,
                r.CreatedDateTime,
                r.ModifiedDateTime,
                r.IsRemoved
            FROM dbo.StockRequests r
            INNER JOIN dbo.AppUsers u ON u.Id = r.UserId
            INNER JOIN dbo.Departments d ON d.Id = r.DepartmentId
            LEFT JOIN dbo.Warehouses w ON w.Id = r.WarehouseId
            WHERE r.Id = @Id
              AND r.IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);

        return await MainConnector.GetAsync<StockRequest>(sql, parameters);
    }

    public async Task<List<StockRequestItem>> GetItemsAsync(Guid requestId)
    {
        const string sql = """
            SELECT
                ri.Id,
                ri.StockRequestId,
                ri.EquipmentItemId,
                e.Name AS EquipmentItemName,
                ri.Quantity,
                ri.Comment,
                ri.CreatedDateTime,
                ri.ModifiedDateTime,
                ri.IsRemoved
            FROM dbo.StockRequestItems ri
            INNER JOIN dbo.EquipmentItems e ON e.Id = ri.EquipmentItemId
            WHERE ri.StockRequestId = @StockRequestId
              AND ri.IsRemoved = 0
            ORDER BY e.Name;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@StockRequestId", requestId);

        return await MainConnector.GetListAsync<StockRequestItem>(sql, parameters);
    }

    public async Task<Guid> CreateAsync(
        StockRequestBlank blank,
        Guid userId,
        string requestNumber)
    {
        Guid requestId = Guid.NewGuid();
        Guid itemId = Guid.NewGuid();

        const string sql = """
            INSERT INTO dbo.StockRequests
            (
                Id,
                RequestNumber,
                UserId,
                DepartmentId,
                WarehouseId,
                StatusType,
                Comment,
                RejectReason,
                CreatedDateTime,
                IsRemoved
            )
            VALUES
            (
                @RequestId,
                @RequestNumber,
                @UserId,
                @DepartmentId,
                @WarehouseId,
                @StatusType,
                @Comment,
                NULL,
                SYSUTCDATETIME(),
                0
            );

            INSERT INTO dbo.StockRequestItems
            (
                Id,
                StockRequestId,
                EquipmentItemId,
                Quantity,
                Comment,
                CreatedDateTime,
                IsRemoved
            )
            VALUES
            (
                @ItemId,
                @RequestId,
                @EquipmentItemId,
                @Quantity,
                @ItemComment,
                SYSUTCDATETIME(),
                0
            );
            """;

        DynamicParameters parameters = new();
        parameters.Add("@RequestId", requestId);
        parameters.Add("@ItemId", itemId);
        parameters.Add("@RequestNumber", requestNumber);
        parameters.Add("@UserId", userId);
        parameters.Add("@DepartmentId", blank.DepartmentId);
        parameters.Add("@WarehouseId", blank.WarehouseId);
        parameters.Add("@StatusType", (int)StockRequestStatusType.Sent);
        parameters.Add("@Comment", blank.Comment);
        parameters.Add("@EquipmentItemId", blank.EquipmentItemId);
        parameters.Add("@Quantity", blank.Quantity);
        parameters.Add("@ItemComment", blank.ItemComment);

        await MainConnector.ExecuteAsync(sql, parameters);

        return requestId;
    }

    public async Task UpdateStatusAsync(
        Guid requestId,
        StockRequestStatusType statusType,
        string? rejectReason = null)
    {
        const string sql = """
            UPDATE dbo.StockRequests
            SET
                StatusType = @StatusType,
                RejectReason = @RejectReason,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", requestId);
        parameters.Add("@StatusType", (int)statusType);
        parameters.Add("@RejectReason", rejectReason);

        await MainConnector.ExecuteAsync(sql, parameters);
    }
}
