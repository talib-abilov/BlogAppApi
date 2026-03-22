using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.DTOs.UserDTOs
{
    public record LoginDto
    {
        public string EmailOrUsername { get; set; }
        public string Password { get; set; }
    }
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.EmailOrUsername)
                .NotNull()
                .NotEmpty()
                .WithMessage("Email or username must be filled");
            RuleFor(x => x.Password)
                .NotNull()
                .NotEmpty()
                .WithMessage("Password must be filled")
                .MinimumLength(8)
                .WithMessage("Email or password is not correct");
        }
    }
}
