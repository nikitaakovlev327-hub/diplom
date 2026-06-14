using Domain.Manufacturers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Domain.Services.Manufacturers;


public interface IManufacturersService
{
    Task<Result<List<Manufacturer>>> GetAllAsync();

    Task<Result> SaveAsync(ManufacturerBlank blank);

    Task<Result> DeleteAsync(Guid id);
}
