using Domain.Suppliers;
using Tools;

namespace Domain.Services.Suppliers;

public interface ISuppliersService
{
    Task<Result<List<Supplier>>> GetAllAsync();
    Task<Result> SaveAsync(SupplierBlank blank);
    Task<Result> DeleteAsync(Guid id);
}
