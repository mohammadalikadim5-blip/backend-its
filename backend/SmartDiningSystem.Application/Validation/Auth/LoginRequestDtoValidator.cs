using FluentValidation;
using SmartDiningSystem.Application.DTOs.Auth;
namespace SmartDiningSystem.Application.Validation.Auth;

public class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestDtoValidator()
    {
        // Login must accept whatever credentials are stored and let authentication decide
        // (401 on mismatch). Minimum-length rules belong to registration only — enforcing
        // them here locks out valid accounts with short credentials (e.g. the seeded admin).
        RuleFor(request => request.Username)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.Password)
            .NotEmpty()
            .MaximumLength(128);
    }
}
