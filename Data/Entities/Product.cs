namespace PriceList.Data.Entities
{
    /// <summary>
    /// entity for managing products in app.
    /// </summary>
    public class Product : BaseEntity
    {
        /// <summary>
        /// gets or sets product title.
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// gets or set product properties
        /// </summary>
        public required string ProductPropertiesAnswers { get; set; }

        /// <summary>
        /// gets or sets product categories.
        /// </summary>
        public List<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
    }
}
