using Domain.Manufacturers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Manufacturers;

public interface IManufacturersRepository
{
    Task<List<Manufacturer>> GetAllAsync();

    Task<Guid> CreateAsync(ManufacturerBlank blank);

    Task UpdateAsync(ManufacturerBlank blank);

    Task SoftDeleteAsync(Guid id);
}
