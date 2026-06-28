namespace PriceList.Areas.Admin.Models
{
    public class CheckBoxModel
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public bool Value { get; set; }
    }
}
