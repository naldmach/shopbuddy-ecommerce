namespace ShopBuddy.Models.ViewModels
{
    public class ProductViewModel
    {
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
        public string? SearchTerm { get; set; }
        public string? Category { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public IEnumerable<string> Categories { get; set; } = new List<string>();
    }
}
