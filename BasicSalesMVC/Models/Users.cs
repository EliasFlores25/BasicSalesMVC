namespace BasicSalesMVC.Models
{
    public class Users
    {
        public int IdUser { get; set; }
        public string NameUser { get; set; } = null!;
        public string Email { get; set; } = null!;
        public List<Orders> Orders { get; set; } = new List<Orders>();
    }
}
