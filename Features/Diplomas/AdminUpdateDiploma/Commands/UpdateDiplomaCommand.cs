using MediatR;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;

public class UpdateDiplomaCommand : IRequest<bool>
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
}