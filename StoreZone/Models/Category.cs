namespace StoreZone.Models
{
    public class Category : BaseEntity
    {
        [MaxLength(100)]
        public string Icon { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}