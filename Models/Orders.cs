using System.ComponentModel.DataAnnotations;

namespace cafe_Shop_project.Models
{
    public class Orders
    {
        public int Id { get; set; }
        public string? Checknum { get; set; }
        public int UserId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Total { get; set; }
        public User? User { get; set; }

    }

    public class Cart
    {
        public string Id { get; set; }
        public int password { get; set; }
        public int? cardnum { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }

    public class Deleviry
    {
        public int Id { get; set; }
        public string A { get; set; }
    }
    
}
