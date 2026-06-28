

namespace PriceList.Data.Entities
{
    /// <summary>
    /// entity for managing product categories
    /// </summary>
    public class ProductCategory : BaseEntity
    {
        /// <summary>
        /// gets or sets catgory title.
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// gets or sets parent category if exists else value is set to zero.
        /// </summary>
        public int ParentCategoryId { get; set; } = 0;
        public required string ProductPropertisQustions { get; set; }
        public virtual List<Product> Products { get; set; } = new List<Product>();
        public virtual ProductCategory? Parentcategory { get; set; }
        public virtual List<ProductCategory>? ChildProductCategoris { get; set; } = new List<ProductCategory>();
    }
}
