using System.ComponentModel.DataAnnotations;

namespace SkyBookWeb.Models.ViewModels
{
    public class AdminChangePasswordVM
    {
        public string UserId { get; set; }
        [Display(Name = "User Email")]
        public string UserEmail { get; set; }
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("NewPassword", ErrorMessage = "Confirm password and new password dose not match")]
        public string ConfirmPassword { get; set; }
    }
}
