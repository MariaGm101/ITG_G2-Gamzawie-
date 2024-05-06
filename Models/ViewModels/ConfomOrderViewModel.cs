using System.ComponentModel.DataAnnotations;
namespace cafe_Shop_project.Models.ViewModels
{
    public class ConfomOrderViewModel
    {
        [Required]
        [MinLength(4)]
        [Display(Name ="Full Name")]
        public string Name { get; set; }
        [Required]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "Invalid Phone Number")]
        public string? PhoneNumber { get; set; }
        [Required]
        public string? Location { get; set; }
    }
}
