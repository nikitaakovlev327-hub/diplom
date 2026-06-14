using Domain.Categoryes;
using Domain.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Domain.Services.Categoryes;

public interface ICategoriesService
{
    Task<Result<List<Category>>> GetCategoriesAsync();

    Task<Result<List<SubCategory>>> GetSubCategoriesAsync();

    Task<Result<List<Department>>> GetDepartmentsAsync();

    Task<Result> SaveCategoryAsync(CategoryBlank blank);

    Task<Result> DeleteCategoryAsync(Guid id);

    Task<Result> SaveSubCategoryAsync(SubCategoryBlank blank);

    Task<Result> DeleteSubCategoryAsync(Guid id);
}