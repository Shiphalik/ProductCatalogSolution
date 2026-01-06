using ProductCatalog.BAL.DTOs;
using ProductCatalog.BAL.IServices;
using ProductCatalog.DAL.IRepositories;
using ProductCatalog.DAL.Models;

namespace ProductCatalog.BAL.Services
{
    public class ProductServices : IProductServices
    {
        private readonly IProductRepository _productrepository;
        public ProductServices(IProductRepository productRepository)
        {
            _productrepository = productRepository;
        }
        public List<ProductDto> GetAllProducts(string search)
        {
            var query = _productrepository.GetAllProducts();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.ProductName.Contains(search));

            return query.Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Description = p.Description,
                Quantity = p.Quantity,
                Price = p.Price,
                CategoryIds = p.ProductCategories
            .Select(pc => pc.CategoryId).ToList()
            }).ToList();
        }
        public int AddProduct(ProductDto dto)
        {
            var product = new Product()
            {
                ProductName = dto.ProductName,
                Description = dto.Description,
                Quantity = dto.Quantity,
                Price = dto.Price,
                ProductCategories = dto.CategoryIds?.Select(id => new ProductCategory { CategoryId = id }).ToList()
            };
            return _productrepository.AddProduct(product);
        }
        public int UpdateProduct(ProductDto dto)
        {
            var product = new Product()
            {
                ProductId = dto.ProductId,
                ProductName = dto.ProductName,
                Description = dto.Description,
                Quantity = dto.Quantity,
                Price = dto.Price,
                ProductCategories = dto.CategoryIds?.Select(id => new ProductCategory { CategoryId = id }).ToList()
            };
            return _productrepository.UpdateProduct(product);
        }
        public int DeleteUpdate(int productId)
        {
            return _productrepository.DeleteUpdate(productId);
        }
    }
}
