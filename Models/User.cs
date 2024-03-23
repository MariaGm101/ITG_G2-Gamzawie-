using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace cafe_Shop_project.Models
{
    public class User : IdentityUser
    {
        [NotMapped]
        public DateOnly? DOB { get; set; }
        public string?  Name { get; set; }
        public string Discriminator { get; set; }
        public string? Location { get; set; }

    }
    public class RegisterViewModel
    {
        [Required]
        [Remote(action: "IsUserNameAvailable", controller: "Account")]
        public string? UserName { get; set; }
        [Required]
        [EmailAddress]
        [Remote(action: "IsEmailAvailable", controller: "Account")]
        public string? Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "Password and confirmation password do not match.")]
        [Required]
        public string ConfirmPassword { get; set; }
        public string? Discriminator { get; set; }
    }
    public class LoginViewModel
    {
        [Required]
        public string UserName { get; set; }
        //[Required]
        //[EmailAddress]
        //public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
    public class CreateRoleViewModel
    {
        [Required]
        [Display(Name = "Role")]
        public string RoleName { get; set; }
    }
    public class UserRoleViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public bool IsSelected { get; set; }
    }
}
