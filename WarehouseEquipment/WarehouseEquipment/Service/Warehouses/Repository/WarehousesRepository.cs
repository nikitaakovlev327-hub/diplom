using Dapper;
using Domain.Services.Warehouses;
using Domain.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Service.Warehouses.Repository;

public class WarehousesRepository : IWarehousesRepository
{
    public async Task<List<Warehouse>> GetAllAsync()
    {
        const string sql = """
            SELECT
                w.Id,
                w.DepartmentId,
                d.Name AS DepartmentName,
                w.Name,
                w.Code,
                w.Address,
                w.CreatedDateTime,
                w.ModifiedDateTime,
                w.IsRemoved
            FROM dbo.Warehouses w
            INNER JOIN dbo.Departments d ON d.Id = w.DepartmentId
            WHERE w.IsRemoved = 0
            ORDER BY d.Name, w.Name;
            """;

        return await MainConnector.GetListAsync<Warehouse>(sql);
    }

    public async Task<Guid> CreateAsync(WarehouseBlank blank)
    {
        Guid id = Guid.NewGuid();

        const string sql = """
            INSERT INTO dbo.Warehouses
            (
                Id,
                DepartmentId,
                Name,
                Code,
                Address,
                CreatedDateTime,
                IsRemoved
            )
            VALUES
            (
                @Id,
                @DepartmentId,
                @Name,
                @Code,
                @Address,
                SYSUTCDATETIME(),
                0
            );
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);
        parameters.Add("@DepartmentId", blank.DepartmentId);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Code", blank.Code.Trim());
        parameters.Add("@Address", blank.Address);

        await MainConnector.ExecuteAsync(sql, parameters);

        return id;
    }

    public async Task UpdateAsync(WarehouseBlank blank)
    {
        const string sql = """
            UPDATE dbo.Warehouses
            SET
                DepartmentId = @DepartmentId,
                Name = @Name,
                Code = @Code,
                Address = @Address,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", blank.Id);
        parameters.Add("@DepartmentId", blank.DepartmentId);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Code", blank.Code.Trim());
        parameters.Add("@Address", blank.Address);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        const string sql = """
            UPDATE dbo.Warehouses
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
