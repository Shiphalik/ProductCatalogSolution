using Microsoft.EntityFrameworkCore;
using ProductCatalog.DAL.DatabaseContext;
using ProductCatalog.DAL.IRepositories;
using ProductCatalog.DAL.Models;

namespace ProductCatalog.DAL.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public IQueryable<Product> GetAllProducts()
        {
            return _context.Products.Include(p => p.ProductCategories).ThenInclude(pc => pc.Category);
        }
        public int AddProduct(Product request)
        {
            return _context.Database.ExecuteSqlRaw(
                 "EXEC sp_AddProduct @p0,@p1,@p2,@p3",
                 request.ProductName, request.Description, request.Quantity, request.Price);
        }
        public int UpdateProduct(Product request)
        {
            return _context.Database.ExecuteSqlRaw(
                 "EXEC sp_UpdateProduct @p0,@p1,@p2,@p3,@p4",
                 request.ProductId, request.ProductName, request.Description, request.Quantity, request.Price);
        }
        public int DeleteUpdate(int productId)
        {
            return _context.Database.ExecuteSqlRaw(
                 "EXEC sp_DeleteProduct @p0",
                 productId);
        }
    }
}
