using Microsoft.EntityFrameworkCore;
using ProductCatalog.DAL.DatabaseContext;
using ProductCatalog.DAL.IRepositories;

namespace ProductCatalog.DAL.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public void AddMapping(int productId, int categoryId)
        {
            _context.Database.ExecuteSqlRaw(
                  "EXEC sp_AddProductCategory @p0,@p1",
                   productId, categoryId);
        }

        public void DeleteByProduct(int productId)
        {
            _context.ProductCategories.Where(x => x.ProductId == productId).ExecuteDelete();
        }
    }
}
