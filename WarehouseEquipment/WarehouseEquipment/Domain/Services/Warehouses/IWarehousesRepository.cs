using Domain.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Warehouses;

public interface IWarehousesRepository
{
    Task<List<Warehouse>> GetAllAsync();

    Task<Guid> CreateAsync(WarehouseBlank blank);

    Task UpdateAsync(WarehouseBlank blank);

    Task SoftDeleteAsync(Guid id);
}
