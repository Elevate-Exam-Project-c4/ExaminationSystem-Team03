
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Validators;

public class UpdateDiplomaValidator : AbstractValidator<UpdateDiplomaCommand>
{
    public UpdateDiplomaValidator()
    {
        RuleFor(x => x.Title)
            .Cascade(CascadeMode.Stop)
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
