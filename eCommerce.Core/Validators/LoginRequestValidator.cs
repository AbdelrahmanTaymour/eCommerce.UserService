using eCommerce.Core.DTOs;
using FluentValidation;

namespace eCommerce.Core.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.EmailOrPhoneNumber)
            .NotEmpty().WithMessage("Email or phone number is required.")
            .Must(BeValidEmailOrPhone).WithMessage("Invalid email or phone number format.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
            .MaximumLength(100).WithMessage("Password must not exceed 100 characters.");
    }

    private bool BeValidEmailOrPhone(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        // Simple phone check: only digits, optional +, and length between 7 and 15
        if (!value.Contains('@')) 
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^\+?[0-9]{7,15}$");
        
        
        // Simple email check
        try
        {
            var addr = new System.Net.Mail.MailAddress(value);
            return addr.Address == value;
        }
        catch
        {
            return false;
        }
    }

}