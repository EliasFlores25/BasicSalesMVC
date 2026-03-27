namespace BasicSalesMVC.Models
{
    public class Orders
    {
        public int IdOrder { get; set; }
        public Products Products { get; set; } = null!;
        public int ProductId { get; set; }
        public Users Users { get; set; } = null!;
        public int UserId { get; set; }
        public DateTime SaleDate { get; set; }
    }
}