using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Net.Mail;
using System.Net;
using Microsoft.AspNetCore.Authentication;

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

    //public class ResetPasswordViewModel
    //{
    //    [Required]
    //    [EmailAddress]
    //    public string Email { get; set; }
    //    [Required]
    //    [DataType(DataType.Password)]
    //    public string Password { get; set; }
    //    [DataType(DataType.Password)]
    //    [Display(Name = "Confirm password")]
    //    [Compare("Password", ErrorMessage = "Password and Confirm Password must match")]
    //    public string ConfirmPassword { get; set; }
    //    public string Token { get; set; }
    //}

    //public class AddPasswordViewModel
    //{
    //    [Required]
    //    [DataType(DataType.Password)]
    //    [Display(Name = "New password")]
    //    public string NewPassword { get; set; }
    //    [DataType(DataType.Password)]
    //    [Display(Name = "Confirm new password")]
    //    [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
    //    public string ConfirmPassword { get; set; }
    //}

    //public class ChangePasswordViewModel
    //{
    //    [Required]
    //    [DataType(DataType.Password)]
    //    [Display(Name = "Current Password")]
    //    public string OldPassword { get; set; }
    //    [Required]
    //    [DataType(DataType.Password)]
    //    [Display(Name = "New Password")]
    //    public string NewPassword { get; set; }
    //    [DataType(DataType.Password)]
    //    [Display(Name = "Confirm New Password")]
    //    [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
    //    public string ConfirmPassword { get; set; }
    //}

    //public class ForgotPasswordViewModel
    //{
    //    [Required]
    //    [EmailAddress]
    //    public string Email { get; set; }
    //}
    //public class RegisterViewModel
    //{
    //    [Required]
    //    [Remote(action: "IsUserNameAvailable", controller: "Account")]
    //    public string? UserName { get; set; }
    //    [Required]
    //    [EmailAddress]
    //    [Remote(action: "IsEmailAvailable", controller: "Account")]
    //    public string? Email { get; set; }
    //    [Required]
    //    [DataType(DataType.Password)]
    //    public string Password { get; set; }
    //    [DataType(DataType.Password)]
    //    [Display(Name = "Confirm password")]
    //    [Compare("Password", ErrorMessage = "Password and confirmation password do not match.")]
    //    [Required]
    //    public string ConfirmPassword { get; set; }
    //    public string? Discriminator { get; set; }
    //}
    //public class LoginViewModel
    //{
    //    [Required]
    //    public string UserName { get; set; }
    //    [Required]
    //    [EmailAddress]
    //    public string Email { get; set; }
    //    [Required]
    //    [DataType(DataType.Password)]
    //    public string Password { get; set; }
    //    [Display(Name = "Remember Me")]
    //    public bool RememberMe { get; set; }

    //    public string? ReturnUrl { get; set; }
    //    public IList<AuthenticationScheme>? ExternalLogins { get; set; }
    //}

    //public class CreateRoleViewModel
    //{
    //    [Required]
    //    [Display(Name = "Role")]
    //    public string RoleName { get; set; }
    //}

    //public class EditRoleViewModel
    //{
    //    [Required]
    //    public string Id { get; set; }
    //    [Required(ErrorMessage = "Role Name is Required")]
    //    public string RoleName { get; set; }
    //    //public string? Description { get; set; }
    //    public List<string>? Users { get; set; }
    //    public List<string>? Claims { get; set; }
    //}

    //public class UserRoleViewModel
    //{
    //    public string UserId { get; set; }
    //    public string UserName { get; set; }
    //    public bool IsSelected { get; set; }
    //}

    //public class EditUserViewModel
    //{
    //    //To avoid NullReferenceExceptions at runtime,
    //    //initialise Claims and Roles with a new list in the constructor.
    //    public EditUserViewModel()
    //    {
    //        Claims = new List<string>();
    //        Roles = new List<string>();
    //    }
    //    [Required]
    //    public string Id { get; set; }
    //    [Required]
    //    [Display(Name = "User Name")]
    //    public string UserName { get; set; }
    //    [Required]
    //    [EmailAddress]
    //    public string Email { get; set; }
    //    //[Display(Name = "First Name")]
    //    //public string? FirstName { get; set; }
    //    //[Display(Name = "Last Name")]
    //    //public string? LastName { get; set; }
    //    public List<string> Claims { get; set; }
    //    public IList<string> Roles { get; set; }
    //}

    //public class UserRolesViewModel
    //{
    //    public string RoleId { get; set; }
    //    public string RoleName { get; set; }
    //    //public string? Description { get; set; }
    //    public bool IsSelected { get; set; }
    //}

    //public class UserClaim
    //{
    //    public string ClaimType { get; set; }
    //    public bool IsSelected { get; set; }
    //}

    //public class UserClaimsViewModel
    //{
    //    public UserClaimsViewModel()
    //    {
    //        //To Avoid runtime exception, we are initializing the Cliams property
    //        Cliams = new List<UserClaim>();
    //    }
    //    public string UserId { get; set; }
    //    public List<UserClaim> Cliams { get; set; }
    //}

    //public static class ClaimsStore
    //{
    //    public static List<Claim> GetAllClaims()
    //    {
    //        return new List<Claim>()
    //        {
    //            // Initializes a new instance of the Claim class with the specified claim type, and value.
    //            new Claim("Create Role", "Create Role"),
    //            new Claim("Edit Role", "Edit Role"),
    //            new Claim("Delete Role", "Delete Role")
    //        };
    //    }
    //}

    //public class RoleClaim
    //{
    //    public string ClaimType { get; set; }
    //    public bool IsSelected { get; set; }
    //}

    //public class RoleClaimsViewModel
    //{
    //    public RoleClaimsViewModel()
    //    {
    //        //To Avoid runtime exception, we are initializing the Cliams property
    //        Claims = new List<RoleClaim>();
    //    }
    //    public string RoleId { get; set; }
    //    public List<RoleClaim> Claims { get; set; }
    //}

    //public interface ISenderEmail
    //{
    //    Task SendEmailAsync(string ToEmail, string Subject, string Body, bool IsBodyHtml = false);
    //}

    //public class EmailSender : ISenderEmail
    //{
    //    private readonly IConfiguration _configuration;
    //    public EmailSender(IConfiguration configuration)
    //    {
    //        _configuration = configuration;
    //    }
    //    public Task SendEmailAsync(string ToEmail, string Subject, string Body, bool IsBodyHtml = false)
    //    {
    //        string MailServer = _configuration["EmailSettings:MailServer"];
    //        string FromEmail = _configuration["EmailSettings:FromEmail"];
    //        string Password = _configuration["EmailSettings:Password"];
    //        int Port = int.Parse(_configuration["EmailSettings:MailPort"]);
    //        var client = new SmtpClient(MailServer, Port)
    //        {
    //            Credentials = new NetworkCredential(FromEmail, Password),
    //            EnableSsl = true,
    //        };
    //        MailMessage mailMessage = new MailMessage(FromEmail, ToEmail, Subject, Body)
    //        {
    //            IsBodyHtml = IsBodyHtml
    //        };
    //        return client.SendMailAsync(mailMessage);
    //    }
    //}
}
