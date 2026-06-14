using Dapper;
using Domain.Services.Stock;
using Domain.Stock;
using Tools;

namespace Service.Stock.Repository;

public class StockBalancesRepository : IStockBalancesRepository
{
    public async Task<List<StockBalance>> GetAllAsync()
    {
        const string sql = """
            SELECT
                sb.Id,
                sb.WarehouseId,
                w.Name AS WarehouseName,
                sb.StorageLocationId,
                sl.Name AS StorageLocationName,
                sb.EquipmentItemId,
                e.Name AS EquipmentItemName,
                d.Name AS DepartmentName,
                c.Name AS CategoryName,
                e.Unit,
                sb.Quantity,
                e.MinQuantity,
                sb.CreatedDateTime,
                sb.ModifiedDateTime,
                sb.IsRemoved
            FROM dbo.StockBalances sb
            INNER JOIN dbo.Warehouses w ON w.Id = sb.WarehouseId
            INNER JOIN dbo.EquipmentItems e ON e.Id = sb.EquipmentItemId
            INNER JOIN dbo.Departments d ON d.Id = e.DepartmentId
            INNER JOIN dbo.Categories c ON c.Id = e.CategoryId
            LEFT JOIN dbo.StorageLocations sl ON sl.Id = sb.StorageLocationId
            WHERE sb.IsRemoved = 0
              AND w.IsRemoved = 0
              AND e.IsRemoved = 0
            ORDER BY w.Name, e.Name;
            """;

        return await MainConnector.GetListAsync<StockBalance>(sql);
    }

    public async Task<Guid> CreateOrUpdateAsync(StockBalanceBlank blank)
    {
        Guid id = blank.Id is null || blank.Id == Guid.Empty
            ? Guid.NewGuid()
            : blank.Id.Value;

        const string sql = """
            DECLARE @ExistingId UNIQUEIDENTIFIER;

            SELECT @ExistingId = Id
            FROM dbo.StockBalances
            WHERE WarehouseId = @WarehouseId
              AND EquipmentItemId = @EquipmentItemId
              AND (
                    (@StorageLocationId IS NULL AND StorageLocationId IS NULL)
                    OR StorageLocationId = @StorageLocationId
                  )
              AND IsRemoved = 0;

            IF @ExistingId IS NULL
            BEGIN
                INSERT INTO dbo.StockBalances
                (
                    Id,
                    WarehouseId,
                    StorageLocationId,
                    EquipmentItemId,
                    Quantity,
                    CreatedDateTime,
                    IsRemoved
                )
                VALUES
                (
                    @Id,
                    @WarehouseId,
                    @StorageLocationId,
                    @EquipmentItemId,
                    @Quantity,
                    SYSUTCDATETIME(),
                    0
                );
            END
            ELSE
            BEGIN
                UPDATE dbo.StockBalances
                SET
                    Quantity = @Quantity,
                    ModifiedDateTime = SYSUTCDATETIME()
                WHERE Id = @ExistingId;

                SET @Id = @ExistingId;
            END;

            SELECT @Id;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);
        parameters.Add("@WarehouseId", blank.WarehouseId);
        parameters.Add("@StorageLocationId", blank.StorageLocationId);
        parameters.Add("@EquipmentItemId", blank.EquipmentItemId);
        parameters.Add("@Quantity", blank.Quantity);

        Guid resultId = await MainConnector.GetAsync<Guid>(sql, parameters);

        return resultId;
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        const string sql = """
            UPDATE dbo.StockBalances
            SET
                IsRemoved = 1,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);

        await MainConnector.ExecuteAsync(sql, parameters);
    }
}