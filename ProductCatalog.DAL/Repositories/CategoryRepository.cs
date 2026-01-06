using Microsoft.EntityFrameworkCore;
using ProductCatalog.DAL.DatabaseContext;
using ProductCatalog.DAL.IRepositories;
using ProductCatalog.DAL.Models;

namespace ProductCatalog.DAL.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public IQueryable<Category> GetAllCategories()
        {
            return _context.Categories;
        }
        public int AddCategory(Category request)
        {
            return _context.Database.ExecuteSqlRaw(
                 "EXEC sp_AddCategory @p0,@p1",
                  request.CategoryName, request.Description);
        }
        public int UpdateCategory(Category request)
        {
            return _context.Database.ExecuteSqlRaw(
                  "EXEC sp_UpdateCategory @p0,@p1,@p2",
                  request.CategoryId, request.CategoryName, request.Description);
        }
        public int DeleteCategory(int categoryId)
        {
            return _context.Database.ExecuteSqlRaw(
                  "EXEC sp_DeleteCategory @p0", categoryId);
        }
    }
}
