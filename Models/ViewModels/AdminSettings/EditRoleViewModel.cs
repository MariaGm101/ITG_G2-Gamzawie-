using System.ComponentModel.DataAnnotations;
namespace cafe_Shop_project.Models.ViewModels.AdminSettings
{
    public class EditRoleViewModel
    {
        [Required]
        public string? Id { get; set; }
        [Required(ErrorMessage = "Role Name is Required")]
        public string? RoleName { get; set; }
        public List<string>? Users { get; set; }
        public List<string>? Claims { get; set; }
    }
}
