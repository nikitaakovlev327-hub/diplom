using Domain.Categoryes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Categoryes;

public interface ICategoriesRepository
{
    Task<List<Category>> GetCategoriesAsync();

    Task<List<SubCategory>> GetSubCategoriesAsync();

    Task<List<SubCategory>> GetSubCategoriesByCategoryIdAsync(Guid categoryId);

    Task<Guid> CreateCategoryAsync(CategoryBlank blank);

    Task UpdateCategoryAsync(CategoryBlank blank);

    Task SoftDeleteCategoryAsync(Guid id);

    Task<Guid> CreateSubCategoryAsync(SubCategoryBlank blank);

    Task UpdateSubCategoryAsync(SubCategoryBlank blank);

    Task SoftDeleteSubCategoryAsync(Guid id);
}
