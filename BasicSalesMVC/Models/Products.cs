namespace BasicSalesMVC.Models
{
    public class Products
    {
        public int IdProduct { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
        public List<Orders> Orders { get; set; } = new List<Orders>();
    }
}