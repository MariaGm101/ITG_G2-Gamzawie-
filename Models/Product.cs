using System.ComponentModel.DataAnnotations;

namespace cafe_Shop_project.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string product_Name { get; set; }
        [Required]
        public int Price { get; set; }
        [Required]
        public int Qunatity { get; set; }
        [Required]
        public string Description { get; set; }
        public int CategoryId { get; set; }
        //public bool? IsNew { get; set; }
        public Category? category { get; set; }
        //[Required]
        [Display(Name = "Image")]
        public string? Imgpath { get; set; }
    }
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
