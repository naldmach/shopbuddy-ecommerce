using System.ComponentModel.DataAnnotations;

namespace ShopBuddy.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string SessionId { get; set; } = string.Empty;
        
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation property
        public virtual Product Product { get; set; } = null!;
    }
}
