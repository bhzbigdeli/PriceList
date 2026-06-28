using PriceList.Data.Entities;

namespace PriceList.Models
{
    public class CategoryViewModel
    {
        public ProductCategory ProductCategory { get; set; }
        public List<ProductCategory> Childcategories { get; set; }

    }
}
