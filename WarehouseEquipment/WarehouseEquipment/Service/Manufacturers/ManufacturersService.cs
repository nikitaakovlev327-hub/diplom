using Domain.Manufacturers;
using Domain.Services.Manufacturers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Service.Manufacturers;

public class ManufacturersService : IManufacturersService
{
    private readonly IManufacturersRepository _repository;

    public ManufacturersService(IManufacturersRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<Manufacturer>>> GetAllAsync()
    {
        List<Manufacturer> manufacturers = await _repository.GetAllAsync();
        return Result<List<Manufacturer>>.Success(manufacturers);
    }

    public async Task<Result> SaveAsync(ManufacturerBlank blank)
    {
        if (string.IsNullOrWhiteSpace(blank.Name))
            return Result.Failure("Введите название производителя.");

        if (blank.Id is null || blank.Id == Guid.Empty)
            await _repository.CreateAsync(blank);
        else
            await _repository.UpdateAsync(blank);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure("Производитель не выбран.");

        await _repository.SoftDeleteAsync(id);

        return Result.Success();
    }
}
