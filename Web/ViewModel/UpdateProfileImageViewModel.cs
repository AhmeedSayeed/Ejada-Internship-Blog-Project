using System.ComponentModel.DataAnnotations;

namespace Web.ViewModel
{
    public class UpdateProfileImageViewModel
    {
        [Display(Name = "Profile Image")]
        public IFormFile? ProfileImage { get; set; }
    }
}
