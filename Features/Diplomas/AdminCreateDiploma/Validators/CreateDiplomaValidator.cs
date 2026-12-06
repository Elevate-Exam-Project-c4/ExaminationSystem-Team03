
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Validators;

public class CreateDiplomaValidator : AbstractValidator<CreateDiplomaCommand>
{
    public CreateDiplomaValidator()
    {
        RuleFor(x => x.Title)
            .Cascade(CascadeMode.Stop) // stops validation on the first failure for the Title property
            .NotEmpty()
            .WithMessage("Title is required.")
            .Must(title => title.Trim().Length >= 3)
            .WithMessage("Title must be at least 3 characters.")
            .Must(title => title.Trim().Length <= 200)
            .WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters.");
    }
}
