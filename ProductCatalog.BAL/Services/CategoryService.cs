using ProductCatalog.BAL.DTOs;
using ProductCatalog.BAL.IServices;
using ProductCatalog.DAL.IRepositories;
using ProductCatalog.DAL.Models;

namespace ProductCatalog.BAL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public List<CategoryDto> GetAllCategories()
        {
            return _categoryRepository.GetAllCategories().Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description
            }).ToList();
        }
        public int AddCategory(CategoryDto request)
        {
            var category = new Category()
            {
                CategoryName = request.CategoryName,
                Description = request.Description,
            };
            return _categoryRepository.AddCategory(category);
        }
        public int UpdateCategory(CategoryDto request)
        {
            var category = new Category()
            {
                CategoryId = request.CategoryId,
                CategoryName = request.CategoryName,
                Description = request.Description,
            };
            return _categoryRepository.UpdateCategory(category);
        }
        public int DeleteCategory(int categoryId)
        {
            return _categoryRepository.DeleteCategory(categoryId);
        }
    }
}
