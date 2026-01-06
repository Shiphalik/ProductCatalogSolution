using ProductCatalog.BAL.DTOs;

namespace ProductCatalog.BAL.IServices
{
    public interface ICategoryService
    {
        /// <summary>
        /// Get All Categories
        /// </summary>
        /// <returns></returns>
        List<CategoryDto> GetAllCategories();

        /// <summary>
        /// Add Category
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int AddCategory(CategoryDto request);

        /// <summary>
        /// Update Category
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int UpdateCategory(CategoryDto request);

        /// <summary>
        /// Delete Category
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        int DeleteCategory(int categoryId);
    }
}
