using Domain.Departments;
using Domain.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Domain.Services.Warehouses;

public interface IWarehousesService
{
    Task<Result<List<Warehouse>>> GetAllAsync();

    Task<Result<List<Department>>> GetDepartmentsAsync();

    Task<Result> SaveAsync(WarehouseBlank blank);

    Task<Result> DeleteAsync(Guid id);
}
