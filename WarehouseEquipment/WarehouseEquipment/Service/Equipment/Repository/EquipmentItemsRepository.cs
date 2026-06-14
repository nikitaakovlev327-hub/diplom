using Dapper;
using Domain.Equipment;
using Domain.Services.Equipment;
using Tools;

namespace Service.Equipment.Repository;

public class EquipmentItemsRepository : IEquipmentItemsRepository
{
    public async Task<List<EquipmentItem>> GetAllAsync()
    {
        const string sql = """
            SELECT
                e.Id,
                e.DepartmentId,
                d.Name AS DepartmentName,
                e.CategoryId,
                c.Name AS CategoryName,
                e.SubCategoryId,
                sc.Name AS SubCategoryName,
                e.ManufacturerId,
                m.Name AS ManufacturerName,
                e.Name,
                e.Description,
                e.Model,
                e.Article,
                e.SerialNumber,
                e.InventoryNumber,
                e.Unit,
                e.Price,
                e.MinQuantity,
                e.CreatedDateTime,
                e.ModifiedDateTime,
                e.IsRemoved
            FROM dbo.EquipmentItems e
            INNER JOIN dbo.Departments d ON d.Id = e.DepartmentId
            INNER JOIN dbo.Categories c ON c.Id = e.CategoryId
            LEFT JOIN dbo.SubCategories sc ON sc.Id = e.SubCategoryId
            LEFT JOIN dbo.Manufacturers m ON m.Id = e.ManufacturerId
            WHERE e.IsRemoved = 0
            ORDER BY e.Name;
            """;

        return await MainConnector.GetListAsync<EquipmentItem>(sql);
    }

    public async Task<Guid> CreateAsync(EquipmentItemBlank blank)
    {
        Guid id = Guid.NewGuid();

        const string sql = """
            INSERT INTO dbo.EquipmentItems
            (
                Id,
                DepartmentId,
                CategoryId,
                SubCategoryId,
                ManufacturerId,
                Name,
                Description,
                Model,
                Article,
                SerialNumber,
                InventoryNumber,
                Unit,
                Price,
                MinQuantity,
                CreatedDateTime,
                IsRemoved
            )
            VALUES
            (
                @Id,
                @DepartmentId,
                @CategoryId,
                @SubCategoryId,
                @ManufacturerId,
                @Name,
                @Description,
                @Model,
                @Article,
                @SerialNumber,
                @InventoryNumber,
                @Unit,
                @Price,
                @MinQuantity,
                SYSUTCDATETIME(),
                0
            );
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);
        parameters.Add("@DepartmentId", blank.DepartmentId);
        parameters.Add("@CategoryId", blank.CategoryId);
        parameters.Add("@SubCategoryId", blank.SubCategoryId);
        parameters.Add("@ManufacturerId", blank.ManufacturerId);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Description", blank.Description);
        parameters.Add("@Model", blank.Model);
        parameters.Add("@Article", blank.Article);
        parameters.Add("@SerialNumber", blank.SerialNumber);
        parameters.Add("@InventoryNumber", blank.InventoryNumber);
        parameters.Add("@Unit", blank.Unit.Trim());
        parameters.Add("@Price", blank.Price);
        parameters.Add("@MinQuantity", blank.MinQuantity);

        await MainConnector.ExecuteAsync(sql, parameters);

        return id;
    }

    public async Task UpdateAsync(EquipmentItemBlank blank)
    {
        const string sql = """
            UPDATE dbo.EquipmentItems
            SET
                DepartmentId = @DepartmentId,
                CategoryId = @CategoryId,
                SubCategoryId = @SubCategoryId,
                ManufacturerId = @ManufacturerId,
                Name = @Name,
                Description = @Description,
                Model = @Model,
                Article = @Article,
                SerialNumber = @SerialNumber,
                InventoryNumber = @InventoryNumber,
                Unit = @Unit,
                Price = @Price,
                MinQuantity = @MinQuantity,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", blank.Id);
        parameters.Add("@DepartmentId", blank.DepartmentId);
        parameters.Add("@CategoryId", blank.CategoryId);
        parameters.Add("@SubCategoryId", blank.SubCategoryId);
        parameters.Add("@ManufacturerId", blank.ManufacturerId);
        parameters.Add("@Name", blank.Name.Trim());
        parameters.Add("@Description", blank.Description);
        parameters.Add("@Model", blank.Model);
        parameters.Add("@Article", blank.Article);
        parameters.Add("@SerialNumber", blank.SerialNumber);
        parameters.Add("@InventoryNumber", blank.InventoryNumber);
        parameters.Add("@Unit", blank.Unit.Trim());
        parameters.Add("@Price", blank.Price);
        parameters.Add("@MinQuantity", blank.MinQuantity);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        const string sql = """
            UPDATE dbo.EquipmentItems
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
