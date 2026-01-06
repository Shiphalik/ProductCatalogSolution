using ProductCatalog.BAL.DTOs;

namespace ProductCatalog.BAL.IServices
{
    public interface IProductServices
    {
        /// <summary>
        /// Get All Products
        /// </summary>
        /// <returns></returns>
        List<ProductDto> GetAllProducts(string search);

        /// <summary>
        /// Add Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int AddProduct(ProductDto dto);

        /// <summary>
        /// Update Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        int UpdateProduct(ProductDto dto);

        /// <summary>
        /// Delete Product
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        int DeleteUpdate(int productId);
    }
}
