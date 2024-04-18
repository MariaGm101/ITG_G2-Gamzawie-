using System.ComponentModel.DataAnnotations;

namespace cafe_Shop_project.Models.ViewModels.AdminSettings
{
    public class CreateRoleViewModel
    {
        [Required]
        [Display(Name = "Role")]
        public string? RoleName { get; set; }
    }
}
