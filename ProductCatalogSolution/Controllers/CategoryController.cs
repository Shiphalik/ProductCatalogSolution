using Microsoft.AspNetCore.Mvc;
using ProductCatalog.BAL.DTOs;
using ProductCatalog.BAL.IServices;

namespace ProductCatalog.UI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _service;
        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        /// <summary>
        /// View
        /// </summary>
        /// <returns></returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Get All Categories
        /// </summary>
        /// <returns></returns>
        [HttpGet("getAllCategories")]
        public IActionResult GetAllCategories()
        {
            return Json(_service.GetAllCategories());
        }

        /// <summary>
        /// Add Category
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("addCategory")]
        public IActionResult AddCategory(CategoryDto dto)
        {
            var result = _service.AddCategory(dto);
            if (result > 0) return Ok(new { message = "Category saved successfully" });
            return BadRequest(new { message = "Failed to save category" });
        }

        /// <summary>
        /// Update Category
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("updateCategory")]
        public IActionResult UpdateCategory(CategoryDto dto)
        {
            var result = _service.UpdateCategory(dto);
            if (result > 0) return Ok(new { message = "Category updated successfully" });
            return BadRequest(new { message = "Failed to update category" });
        }

        /// <summary>
        /// Delete Category
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("deleteCategory{id}")]
        public IActionResult DeleteCategory(int id)
        {
            var result = _service.DeleteCategory(id);
            if (result > 0) return Ok(new { message = "Category deleted successfully" });
            return BadRequest(new { message = "Failed to delete category" });
        }
    }
}
