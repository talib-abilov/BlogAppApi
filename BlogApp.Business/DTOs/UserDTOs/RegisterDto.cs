using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BlogApp.Business.DTOs.UserDTOs
{
    public record RegisterDto
    {
        public string Name {  get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

    }
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x=>x.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("Name must be filled")
                .MaximumLength(50)
                .MinimumLength(3);
            RuleFor(x => x.UserName)
                .NotNull()
                .NotEmpty()
                .WithMessage("UserName must be filled")
                .MinimumLength(4);
            RuleFor(x => x.Email)
                .NotEmpty()
                .NotNull()
                .Must(x =>
                {
                    Regex regex = new Regex("^[a-z0-9]+(?!.*(?:\\+{2,}|\\-{2,}|\\.{2,}))(?:[\\.+\\-]{0,1}[a-z0-9])*@gmail\\.com$");
                    var math = regex.Match(x);
                    return math.Success;
                });
            RuleFor(x => x.Password)
                .NotEmpty()
                .NotNull()
                .MinimumLength(8)
                .WithMessage("Password must be 8 charecter at least");
            RuleFor(x => x)
                .Must(x=>x.Password==x.ConfirmPassword);
                 
        }
    }
}
