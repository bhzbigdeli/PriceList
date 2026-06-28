using PriceList.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace PriceList.Areas.Admin.Models
{
    public class ProductCategoryViewModel
    {
        public int Id { get; set; }
        [Display(Name = "عنوان")]
        public required string Title { get; set; }

        /// <summary>
        /// gets or sets parent category if exists else value is set to zero.
        /// </summary>
        [Display(Name = "دسته بندی پدر")]
        public int ParentCategoryId { get; set; } = 0;
        [Display(Name = "رشته مشخصات")]
        public required string ProductPropertisQustions { get; set; }
        [Display(Name = "تاریخ ایجاد")]
        public DateTime CreatedDate { get; set; }
        [Display(Name = "تاریخ آخرین ویرایش")]
        public DateTime LastUpdateDate { get; set; }
        [Display(Name = "دسته بندی پدر")]
        public ProductCategory? ParentCategory{ get; set; }
        public List<ProductCategory> ChildProducCategories { get; set; } = new List<ProductCategory>();
    }
}
