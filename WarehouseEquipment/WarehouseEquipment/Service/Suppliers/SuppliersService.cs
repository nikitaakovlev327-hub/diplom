using Domain.Services.Suppliers;
using Domain.Suppliers;
using Tools;

namespace Service.Suppliers;

public class SuppliersService : ISuppliersService
{
    private readonly ISuppliersRepository _repository;

    public SuppliersService(ISuppliersRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<Supplier>>> GetAllAsync()
    {
        List<Supplier> suppliers = await _repository.GetAllAsync();
        return Result<List<Supplier>>.Success(suppliers);
    }

    public async Task<Result> SaveAsync(SupplierBlank blank)
    {
        if (string.IsNullOrWhiteSpace(blank.Name))
            return Result.Failure("Название поставщика обязательно.");

        if (blank.Id is null || blank.Id == Guid.Empty)
            await _repository.CreateAsync(blank);
        else
            await _repository.UpdateAsync(blank);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure("Поставщик не выбран.");

        await _repository.SoftDeleteAsync(id);

        return Result.Success();
    }
}
