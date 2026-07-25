using System.ComponentModel.DataAnnotations;

namespace Web.ViewModel
{
    public class UpdateProfileViewModel
    {
        [Display(Name = "Username")]
        [StringLength(50, MinimumLength = 3)]
        public string? UserName { get; set; }

        [Display(Name = "Email")]
        [EmailAddress]
        public string? Email { get; set; }

        [Display(Name = "Biography")]
        [StringLength(500)]
        [DataType(DataType.MultilineText)]
        public string? Bio { get; set; }

        [Display(Name = "Current password")]
        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        [Display(Name = "New password")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        public string? NewPassword { get; set; }

        public string? CurrentImageUrl { get; set; }
        public string? CurrentUserName { get; set; }
    }
}
