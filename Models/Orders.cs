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
}
