using ProductCatalog.DAL.Models;

namespace ProductCatalog.DAL.IRepositories
{
    public interface IProductRepository
    {
        /// <summary>
        /// Get All Products
        /// </summary>
        /// <returns></returns>
        IQueryable<Product> GetAllProducts();

        /// <summary>
        /// Add Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int AddProduct(Product request);

        /// <summary>
        /// Update Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int UpdateProduct(Product request);

        /// <summary>
        /// Delete Product
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        int DeleteUpdate(int productId);
    }
}
