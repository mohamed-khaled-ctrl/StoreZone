namespace StoreZone.Models
{
    public class Product : BaseEntity
    {
        public decimal Price { get; set; }

        [MaxLength(2500)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

      
    }
}