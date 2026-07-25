using FluentValidation;
using Web.ViewModel;

namespace Web.Validation
{
    public class UpdateProfileImageViewModelValidator : AbstractValidator<UpdateProfileImageViewModel>
    {
        private readonly int maxFileSize;
        private readonly string[] allowedExtensions;

        public UpdateProfileImageViewModelValidator(IConfiguration configuration)
        {
            maxFileSize = configuration.GetValue<int>("FileStorageSettings:MaxFileSizeMB");
            allowedExtensions = configuration.GetSection("FileStorageSettings:AllowedExtensions").Get<string[]>() ?? Array.Empty<string>();

            RuleFor(x => x.ProfileImage)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Please select an image to upload.")
                .Must(BeAValidImage).WithMessage("Only the following extensions are allowed: {string.Join(\", \", _allowedExtensions)}")
                .Must(BeUnderSizeLimit).WithMessage($"Image size must not exceed {maxFileSize} MB.");
        }

        private bool BeAValidImage(IFormFile? file)
        {
            if (file == null) return false;
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }

        private bool BeUnderSizeLimit(IFormFile? file)
        {
            if (file == null) return false;
            return file.Length <= maxFileSize * 1024 * 1024;
        }
    }
}
