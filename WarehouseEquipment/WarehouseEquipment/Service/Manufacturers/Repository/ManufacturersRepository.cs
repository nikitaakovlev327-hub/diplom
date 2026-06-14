using Dapper;
using Domain.Manufacturers;
using Domain.Services.Manufacturers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Service.Manufacturers;

public class ManufacturersRepository : IManufacturersRepository
{
    public async Task<List<Manufacturer>> GetAllAsync()
    {
        const string sql = """
            SELECT
                Id,
                Name,
                Country,
                CreatedDateTime,
                ModifiedDateTime,
                IsRemoved
            FROM dbo.Manufacturers
            WHERE IsRemoved = 0
            ORDER BY Name;
            """;

        return await MainConnector.GetListAsync<Manufacturer>(sql);
    }

    public async Task<Guid> CreateAsync(ManufacturerBlank blank)
    {
        Guid id = Guid.NewGuid();

        const string sql = """
            INSERT INTO dbo.Manufacturers
            (
                Id,
                Name,
                Country,
                CreatedDateTime,
                IsRemoved
            )
            VALUES
            (
                @Id,
                @Name,
                @Country,
                SYSUTCDATETIME(),
                0
            );
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Country", blank.Country);

        await MainConnector.ExecuteAsync(sql, parameters);

        return id;
    }

    public async Task UpdateAsync(ManufacturerBlank blank)
    {
        const string sql = """
            UPDATE dbo.Manufacturers
            SET
                Name = @Name,
                Country = @Country,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", blank.Id);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Country", blank.Country);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        const string sql = """
            UPDATE dbo.Manufacturers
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
