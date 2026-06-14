using Dapper;
using Domain.Categoryes;
using Domain.Services.Categoryes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Service.Categoryes.Repository;

public class CategoriesRepository : ICategoriesRepository
{
    public async Task<List<Category>> GetCategoriesAsync()
    {
        const string sql = """
            SELECT
                c.Id,
                c.DepartmentId,
                d.Name AS DepartmentName,
                c.Name,
                c.Description,
                c.CreatedDateTime,
                c.ModifiedDateTime,
                c.IsRemoved
            FROM dbo.Categories c
            LEFT JOIN dbo.Departments d ON d.Id = c.DepartmentId
            WHERE c.IsRemoved = 0
            ORDER BY c.Name;
            """;

        return await MainConnector.GetListAsync<Category>(sql);
    }

    public async Task<List<SubCategory>> GetSubCategoriesAsync()
    {
        const string sql = """
            SELECT
                sc.Id,
                sc.CategoryId,
                c.Name AS CategoryName,
                sc.Name,
                sc.Description,
                sc.CreatedDateTime,
                sc.ModifiedDateTime,
                sc.IsRemoved
            FROM dbo.SubCategories sc
            INNER JOIN dbo.Categories c ON c.Id = sc.CategoryId
            WHERE sc.IsRemoved = 0
            ORDER BY c.Name, sc.Name;
            """;

        return await MainConnector.GetListAsync<SubCategory>(sql);
    }

    public async Task<List<SubCategory>> GetSubCategoriesByCategoryIdAsync(Guid categoryId)
    {
        const string sql = """
            SELECT
                sc.Id,
                sc.CategoryId,
                c.Name AS CategoryName,
                sc.Name,
                sc.Description,
                sc.CreatedDateTime,
                sc.ModifiedDateTime,
                sc.IsRemoved
            FROM dbo.SubCategories sc
            INNER JOIN dbo.Categories c ON c.Id = sc.CategoryId
            WHERE sc.IsRemoved = 0
              AND sc.CategoryId = @CategoryId
            ORDER BY sc.Name;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@CategoryId", categoryId);

        return await MainConnector.GetListAsync<SubCategory>(sql, parameters);
    }

    public async Task<Guid> CreateCategoryAsync(CategoryBlank blank)
    {
        Guid id = Guid.NewGuid();

        const string sql = """
            INSERT INTO dbo.Categories
            (
                Id,
                DepartmentId,
                Name,
                Description,
                CreatedDateTime,
                IsRemoved
            )
            VALUES
            (
                @Id,
                @DepartmentId,
                @Name,
                @Description,
                SYSUTCDATETIME(),
                0
            );
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);
        parameters.Add("@DepartmentId", blank.DepartmentId);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Description", blank.Description);

        await MainConnector.ExecuteAsync(sql, parameters);

        return id;
    }

    public async Task UpdateCategoryAsync(CategoryBlank blank)
    {
        const string sql = """
            UPDATE dbo.Categories
            SET
                DepartmentId = @DepartmentId,
                Name = @Name,
                Description = @Description,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", blank.Id);
        parameters.Add("@DepartmentId", blank.DepartmentId);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Description", blank.Description);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task SoftDeleteCategoryAsync(Guid id)
    {
        const string sql = """
            UPDATE dbo.Categories
            SET
                IsRemoved = 1,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task<Guid> CreateSubCategoryAsync(SubCategoryBlank blank)
    {
        Guid id = Guid.NewGuid();

        const string sql = """
            INSERT INTO dbo.SubCategories
            (
                Id,
                CategoryId,
                Name,
                Description,
                CreatedDateTime,
                IsRemoved
            )
            VALUES
            (
                @Id,
                @CategoryId,
                @Name,
                @Description,
                SYSUTCDATETIME(),
                0
            );
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);
        parameters.Add("@CategoryId", blank.CategoryId);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Description", blank.Description);

        await MainConnector.ExecuteAsync(sql, parameters);

        return id;
    }

    public async Task UpdateSubCategoryAsync(SubCategoryBlank blank)
    {
        const string sql = """
            UPDATE dbo.SubCategories
            SET
                CategoryId = @CategoryId,
                Name = @Name,
                Description = @Description,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", blank.Id);
        parameters.Add("@CategoryId", blank.CategoryId);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Description", blank.Description);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task SoftDeleteSubCategoryAsync(Guid id)
    {
        const string sql = """
            UPDATE dbo.SubCategories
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
