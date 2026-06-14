using Dapper;
using Domain.Departments;
using Domain.Services.Departments;
using Tools;

namespace Service.Departments.Repository;

public class DepartmentsRepository : IDepartmentsRepository
{
    public async Task<List<Department>> GetAllAsync()
    {
        const string sql = """
            SELECT
                Id,
                Name,
                Code,
                Description,
                CreatedDateTime,
                ModifiedDateTime,
                IsRemoved
            FROM dbo.Departments
            WHERE IsRemoved = 0
            ORDER BY Name;
            """;

        return await MainConnector.GetListAsync<Department>(sql);
    }

    public async Task<Guid> CreateAsync(DepartmentBlank blank)
    {
        Guid id = Guid.NewGuid();

        const string sql = """
            INSERT INTO dbo.Departments
            (
                Id,
                Name,
                Code,
                Description,
                CreatedDateTime,
                IsRemoved
            )
            VALUES
            (
                @Id,
                @Name,
                @Code,
                @Description,
                SYSUTCDATETIME(),
                0
            );
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Code", blank.Code.Trim());
        parameters.Add("@Description", blank.Description);

        await MainConnector.ExecuteAsync(sql, parameters);

        return id;
    }

    public async Task UpdateAsync(DepartmentBlank blank)
    {
        const string sql = """
            UPDATE dbo.Departments
            SET
                Name = @Name,
                Code = @Code,
                Description = @Description,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", blank.Id);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Code", blank.Code.Trim());
        parameters.Add("@Description", blank.Description);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        const string sql = """
            UPDATE dbo.Departments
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
