using ProductCatalog.DAL.Models;

namespace ProductCatalog.DAL.IRepositories
{
    public interface ICategoryRepository
    {
        /// <summary>
        /// Get All Categories
        /// </summary>
        /// <returns></returns>
        IQueryable<Category> GetAllCategories();

        /// <summary>
        /// Add Category
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int AddCategory(Category request);

        /// <summary>
        /// Update Category
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int UpdateCategory(Category request);

        /// <summary>
        /// Delete Category
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        int DeleteCategory(int categoryId);
    }
}
