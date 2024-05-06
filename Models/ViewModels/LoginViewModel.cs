using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;

namespace cafe_Shop_project.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name ="Email Or UserName")]
        public string EmailOrUserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
        public IList<AuthenticationScheme>? ExternalLogins { get; set; }
    }
}
