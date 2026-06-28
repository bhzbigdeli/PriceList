using PriceList.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace PriceList.Areas.Admin.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastUpdateDate { get; set; }
        [Display(Name = "عنوان")]
        public required string Title { get; set; }

        /// <summary>
        /// gets or set product properties
        /// </summary>
        [Display(Name = "مشخصات")]
        public required string ProductPropertiesAnswers { get; set; }

        /// <summary>
        /// gets or sets product categories.
        /// </summary>
        [Display(Name = "دسته بندی ها")]
        public List<CheckBoxModel> ProductCategories { get; set; } = new List<CheckBoxModel>();
    }
}
