using Microsoft.AspNetCore.Mvc;
using ProductCatalog.BAL.DTOs;
using ProductCatalog.BAL.IServices;

namespace ProductCatalog.UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductServices _service;
        public ProductController(IProductServices service)
        {
            _service = service;
        }

        /// <summary>
        /// View
        /// </summary>
        /// <returns></returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Get All Products
        /// </summary>
        /// <returns></returns>
        [HttpGet("getAllProducts")]
        public IActionResult GetAllProducts(string search)
        {
            var data = _service.GetAllProducts(search);
            return Json(data);
        }

        /// <summary>
        /// Add Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("addProduct")]
        public IActionResult AddProduct(ProductDto dto)
        {
            var result = _service.AddProduct(dto);
            if (result > 0) return Ok(new { message = "Product saved successfully" });
            return BadRequest(new { message = "Failed to save product" });
        }

        /// <summary>
        /// Update Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("update")]
        public IActionResult UpdateProduct(ProductDto dto)
        {
            var result = _service.UpdateProduct(dto);
            if (result > 0) return Ok(new { message = "Product update successfully" });
            return BadRequest(new { message = "Failed to save product" });
        }

        /// <summary>
        /// Delete Product
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("delete{id}")]
        public IActionResult DeleteUpdate(int id)
        {
            var result = _service.DeleteUpdate(id);
            if (result > 0) return Ok(new { message = "Product deleted successfully" });
            return BadRequest(new { message = "Failed to delete product" });
        }
    }
}
