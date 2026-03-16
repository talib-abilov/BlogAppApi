using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.DTOs.CategoryDTOs
{
    public record UpdateCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class UpdateCategoryDtoValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("Category name can not be empty")
                .MaximumLength(20)
                .WithMessage("The maximum number of characters is 20")
                .MinimumLength(3)
                .WithMessage("The minumum number of characters is 3");

        }
    }
}
