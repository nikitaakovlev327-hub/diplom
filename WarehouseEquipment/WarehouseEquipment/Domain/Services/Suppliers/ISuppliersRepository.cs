using Domain.Suppliers;

namespace Domain.Services.Suppliers;

public interface ISuppliersRepository
{
    Task<List<Supplier>> GetAllAsync();
    Task<Supplier?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(SupplierBlank blank);
    Task UpdateAsync(SupplierBlank blank);
    Task SoftDeleteAsync(Guid id);
}
