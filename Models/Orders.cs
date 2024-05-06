using System.ComponentModel.DataAnnotations;

namespace cafe_Shop_project.Models
{
    public class Orders
    {
        public int Id { get; set; }
        public string? Checknum { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Total { get; set; }
        public string PaymentType { get; set; }
        public string? UserId { get; set; }
        public User? User { get; set; }
        public List<BasketItem> BasketItems { get; set; }
    }

    public class Cart
    {
        
        public int Id { get; set; }

        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "Invalid CVV")]
        public int CVV { get; set; }
        //[RegularExpression(@"^(0[1-9]|1[0-2])/(20)\d{2}$", ErrorMessage = "Invalid Expiration date")]

        public string ExpDate { get; set; }
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Invalid Credit Card Number")]
        public string cardnum { get; set; }
        public string? UserId { get; set; }
        public User? User { get; set; }
        
    }

    public class BasketItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Product_Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string ImgPath { get; set; }
        public int OrdersId { get; set; }
        //public Orders? Orders { get; set; }
    }

    public class Delivery
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Orders? Orders { get; set; }
        [Display(Name ="Is delivered ?")]
        public bool IsDelivered { get; set; }
    }
}
