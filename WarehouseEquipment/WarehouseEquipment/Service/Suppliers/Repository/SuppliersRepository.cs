using Dapper;
using Domain.Services.Suppliers;
using Domain.Suppliers;
using Service.Suppliers.Repository.Models;
using Tools;

namespace Service.Suppliers.Repository;

public class SuppliersRepository : ISuppliersRepository
{
    public async Task<List<Supplier>> GetAllAsync()
    {
        const string sql = """
            SELECT
                Id,
                Name,
                Inn,
                Kpp,
                ContactPerson,
                Phone,
                Email,
                Address,
                CreatedDateTime,
                ModifiedDateTime,
                IsRemoved
            FROM dbo.Suppliers
            WHERE IsRemoved = 0
            ORDER BY Name;
            """;

        return await MainConnector.GetListAsync<Supplier>(sql);
    }

    public async Task<Supplier?> GetByIdAsync(Guid id)
    {
        const string sql = """
            SELECT
                Id,
                Name,
                Inn,
                Kpp,
                ContactPerson,
                Phone,
                Email,
                Address,
                CreatedDateTime,
                ModifiedDateTime,
                IsRemoved
            FROM dbo.Suppliers
            WHERE Id = @Id AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);

        return await MainConnector.GetAsync<Supplier>(sql, parameters);
    }

    public async Task<Guid> CreateAsync(SupplierBlank blank)
    {
        Guid id = Guid.NewGuid();

        const string sql = """
            INSERT INTO dbo.Suppliers
            (
                Id,
                Name,
                Inn,
                Kpp,
                ContactPerson,
                Phone,
                Email,
                Address,
                CreatedDateTime,
                IsRemoved
            )
            VALUES
            (
                @Id,
                @Name,
                @Inn,
                @Kpp,
                @ContactPerson,
                @Phone,
                @Email,
                @Address,
                SYSUTCDATETIME(),
                0
            );
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);
        parameters.Add("@Name", blank.Name);
        parameters.Add("@Inn", blank.Inn);
        parameters.Add("@Kpp", blank.Kpp);
        parameters.Add("@ContactPerson", blank.ContactPerson);
        parameters.Add("@Phone", blank.Phone);
        parameters.Add("@Email", blank.Email);
        parameters.Add("@Address", blank.Address);

        await MainConnector.ExecuteAsync(sql, parameters);

        return id;
    }

    public async Task UpdateAsync(SupplierBlank blank)
    {
        const string sql = """
            UPDATE dbo.Suppliers
            SET
                Name = @Name,
                Inn = @Inn,
                Kpp = @Kpp,
                ContactPerson = @ContactPerson,
                Phone = @Phone,
                Email = @Email,
                Address = @Address,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", blank.Id);
        parameters.Add("@Name", blank.Name);
        parameters.Add("@Inn", blank.Inn);
        parameters.Add("@Kpp", blank.Kpp);
        parameters.Add("@ContactPerson", blank.ContactPerson);
        parameters.Add("@Phone", blank.Phone);
        parameters.Add("@Email", blank.Email);
        parameters.Add("@Address", blank.Address);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        const string sql = """
            UPDATE dbo.Suppliers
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
