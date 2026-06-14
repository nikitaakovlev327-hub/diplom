using Dapper;
using Domain.Services.Stock;
using Domain.Stock;
using Microsoft.Data.SqlClient;
using Tools;

namespace Service.Stock.Repository;

public class StockOperationsRepository : IStockOperationsRepository
{
    public async Task<List<StockOperation>> GetAllAsync()
    {
        const string sql = """
            SELECT
                o.Id,
                o.OperationNumber,
                o.OperationType,
                o.FromWarehouseId,
                fw.Name AS FromWarehouseName,
                o.ToWarehouseId,
                tw.Name AS ToWarehouseName,
                o.SupplierId,
                s.Name AS SupplierName,
                o.UserId,
                u.FullName AS UserFullName,
                o.StockRequestId,
                o.OperationDate,
                o.Comment,
                COUNT(oi.Id) AS ItemsCount,
                ISNULL(SUM(oi.Quantity), 0) AS TotalQuantity,
                STRING_AGG(e.Name, N', ') AS EquipmentItemsText,
                o.CreatedDateTime,
                o.ModifiedDateTime,
                o.IsRemoved
            FROM dbo.StockOperations o
            LEFT JOIN dbo.Warehouses fw ON fw.Id = o.FromWarehouseId
            LEFT JOIN dbo.Warehouses tw ON tw.Id = o.ToWarehouseId
            LEFT JOIN dbo.Suppliers s ON s.Id = o.SupplierId
            INNER JOIN dbo.AppUsers u ON u.Id = o.UserId
            LEFT JOIN dbo.StockOperationItems oi ON oi.StockOperationId = o.Id AND oi.IsRemoved = 0
            LEFT JOIN dbo.EquipmentItems e ON e.Id = oi.EquipmentItemId
            WHERE o.IsRemoved = 0
            GROUP BY
                o.Id,
                o.OperationNumber,
                o.OperationType,
                o.FromWarehouseId,
                fw.Name,
                o.ToWarehouseId,
                tw.Name,
                o.SupplierId,
                s.Name,
                o.UserId,
                u.FullName,
                o.StockRequestId,
                o.OperationDate,
                o.Comment,
                o.CreatedDateTime,
                o.ModifiedDateTime,
                o.IsRemoved
            ORDER BY o.OperationDate DESC;
            """;

        return await MainConnector.GetListAsync<StockOperation>(sql);
    }

    public async Task<decimal> GetBalanceQuantityAsync(Guid warehouseId, Guid equipmentItemId)
    {
        const string sql = """
            SELECT ISNULL(SUM(Quantity), 0)
            FROM dbo.StockBalances
            WHERE WarehouseId = @WarehouseId
              AND EquipmentItemId = @EquipmentItemId
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@WarehouseId", warehouseId);
        parameters.Add("@EquipmentItemId", equipmentItemId);

        return await MainConnector.GetAsync<decimal>(sql, parameters);
    }

    public async Task<Guid> CreateAsync(
        StockOperationBlank blank,
        Guid userId,
        string operationNumber)
    {
        return await MainConnector.ExecuteInTransactionAsync(async (connection, transaction) =>
        {
            Guid operationId = Guid.NewGuid();
            Guid operationItemId = Guid.NewGuid();

            const string operationSql = """
                INSERT INTO dbo.StockOperations
                (
                    Id,
                    OperationNumber,
                    OperationType,
                    FromWarehouseId,
                    ToWarehouseId,
                    SupplierId,
                    UserId,
                    StockRequestId,
                    OperationDate,
                    Comment,
                    CreatedDateTime,
                    IsRemoved
                )
                VALUES
                (
                    @Id,
                    @OperationNumber,
                    @OperationType,
                    @FromWarehouseId,
                    @ToWarehouseId,
                    @SupplierId,
                    @UserId,
                    @StockRequestId,
                    @OperationDate,
                    @Comment,
                    SYSUTCDATETIME(),
                    0
                );
                """;

            DynamicParameters operationParameters = new();
            operationParameters.Add("@Id", operationId);
            operationParameters.Add("@OperationNumber", operationNumber);
            operationParameters.Add("@OperationType", (int)blank.OperationType);
            operationParameters.Add("@FromWarehouseId", blank.FromWarehouseId);
            operationParameters.Add("@ToWarehouseId", blank.ToWarehouseId);
            operationParameters.Add("@SupplierId", blank.SupplierId);
            operationParameters.Add("@UserId", userId);
            operationParameters.Add("@StockRequestId", blank.StockRequestId);
            operationParameters.Add("@OperationDate", blank.OperationDate);
            operationParameters.Add("@Comment", blank.Comment);

            await connection.ExecuteAsync(operationSql, operationParameters, transaction);

            const string itemSql = """
                INSERT INTO dbo.StockOperationItems
                (
                    Id,
                    StockOperationId,
                    EquipmentItemId,
                    Quantity,
                    Price,
                    CreatedDateTime,
                    IsRemoved
                )
                VALUES
                (
                    @Id,
                    @StockOperationId,
                    @EquipmentItemId,
                    @Quantity,
                    @Price,
                    SYSUTCDATETIME(),
                    0
                );
                """;

            DynamicParameters itemParameters = new();
            itemParameters.Add("@Id", operationItemId);
            itemParameters.Add("@StockOperationId", operationId);
            itemParameters.Add("@EquipmentItemId", blank.EquipmentItemId);
            itemParameters.Add("@Quantity", blank.Quantity);
            itemParameters.Add("@Price", blank.Price);

            await connection.ExecuteAsync(itemSql, itemParameters, transaction);

            switch (blank.OperationType)
            {
                case StockOperationType.Income:
                    await AddBalanceDeltaAsync(
                        connection,
                        transaction,
                        blank.ToWarehouseId!.Value,
                        blank.EquipmentItemId,
                        blank.Quantity);
                    break;

                case StockOperationType.Outcome:
                case StockOperationType.WriteOff:
                case StockOperationType.Sale:
                    await AddBalanceDeltaAsync(
                        connection,
                        transaction,
                        blank.FromWarehouseId!.Value,
                        blank.EquipmentItemId,
                        -blank.Quantity);
                    break;

                case StockOperationType.Transfer:
                    await AddBalanceDeltaAsync(
                        connection,
                        transaction,
                        blank.FromWarehouseId!.Value,
                        blank.EquipmentItemId,
                        -blank.Quantity);

                    await AddBalanceDeltaAsync(
                        connection,
                        transaction,
                        blank.ToWarehouseId!.Value,
                        blank.EquipmentItemId,
                        blank.Quantity);
                    break;

                case StockOperationType.Inventory:
                    await SetBalanceQuantityAsync(
                        connection,
                        transaction,
                        blank.ToWarehouseId!.Value,
                        blank.EquipmentItemId,
                        blank.Quantity);
                    break;
            }

            return operationId;
        });
    }

    private static async Task AddBalanceDeltaAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        Guid warehouseId,
        Guid equipmentItemId,
        decimal delta)
    {
        const string sql = """
            DECLARE @ExistingId UNIQUEIDENTIFIER;

            SELECT @ExistingId = Id
            FROM dbo.StockBalances
            WHERE WarehouseId = @WarehouseId
              AND EquipmentItemId = @EquipmentItemId
              AND StorageLocationId IS NULL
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
                    NEWID(),
                    @WarehouseId,
                    NULL,
                    @EquipmentItemId,
                    @Delta,
                    SYSUTCDATETIME(),
                    0
                );
            END
            ELSE
            BEGIN
                UPDATE dbo.StockBalances
                SET
                    Quantity = Quantity + @Delta,
                    ModifiedDateTime = SYSUTCDATETIME()
                WHERE Id = @ExistingId;
            END
            """;

        DynamicParameters parameters = new();
        parameters.Add("@WarehouseId", warehouseId);
        parameters.Add("@EquipmentItemId", equipmentItemId);
        parameters.Add("@Delta", delta);

        await connection.ExecuteAsync(sql, parameters, transaction);
    }

    private static async Task SetBalanceQuantityAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        Guid warehouseId,
        Guid equipmentItemId,
        decimal quantity)
    {
        const string sql = """
            DECLARE @ExistingId UNIQUEIDENTIFIER;

            SELECT @ExistingId = Id
            FROM dbo.StockBalances
            WHERE WarehouseId = @WarehouseId
              AND EquipmentItemId = @EquipmentItemId
              AND StorageLocationId IS NULL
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
                    NEWID(),
                    @WarehouseId,
                    NULL,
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
            END
            """;

        DynamicParameters parameters = new();
        parameters.Add("@WarehouseId", warehouseId);
        parameters.Add("@EquipmentItemId", equipmentItemId);
        parameters.Add("@Quantity", quantity);

        await connection.ExecuteAsync(sql, parameters, transaction);
    }
}
