using FluentValidation;
using Web.Validation.Constants;
using Web.ViewModel;

namespace Web.Validation
{
    public class UpdateProfileViewModelValidator : AbstractValidator<UpdateProfileViewModel>
    {
        public UpdateProfileViewModelValidator()
        {
            RuleFor(x => x.UserName)
                .MinimumLength(ValidationConstants.UsernameMinLength).When(x => !string.IsNullOrEmpty(x.UserName))
                .WithMessage($"Username must be at least {ValidationConstants.UsernameMinLength} characters long.")
                .MaximumLength(ValidationConstants.UsernameMaxLength).When(x => !string.IsNullOrEmpty(x.UserName))
                .WithMessage($"Username cannot exceed {ValidationConstants.UsernameMaxLength} characters.");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email)).WithMessage("Invalid email format.");

            RuleFor(x => x.Bio)
                .MaximumLength(ValidationConstants.BioMaxLength).When(x => !string.IsNullOrEmpty(x.Bio))
                .WithMessage($"Bio cannot exceed {ValidationConstants.BioMaxLength} characters.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().When(x => !string.IsNullOrEmpty(x.CurrentPassword))
                .WithMessage("New Password is required when Current Password is provided.")
                .MinimumLength(ValidationConstants.PasswordMinLength).When(x => !string.IsNullOrEmpty(x.NewPassword))
                .WithMessage($"NewPassword must be at least {ValidationConstants.PasswordMinLength} characters long.")
                .Must(p => p.Any(char.IsUpper) && p.Any(char.IsLower) && p.Any(char.IsDigit) && p.Any(c => !char.IsWhiteSpace(c) && !char.IsLetterOrDigit(c)))
                .When(x => !string.IsNullOrEmpty(x.NewPassword))
                .WithMessage("New Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");

            RuleFor(x => x.CurrentPassword)
                .NotEmpty().When(x => !string.IsNullOrEmpty(x.NewPassword))
                .WithMessage("Current Password is required when changing the password.");
        }
    }
}
