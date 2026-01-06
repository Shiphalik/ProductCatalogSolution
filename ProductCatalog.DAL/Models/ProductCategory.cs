using System.ComponentModel.DataAnnotations.Schema;

namespace ProductCatalog.DAL.Models
{
    public class ProductCategory
    {
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
    }
}
