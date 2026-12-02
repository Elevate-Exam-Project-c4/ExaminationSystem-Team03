using MediatR;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Commands;

public class CreateDiplomaCommand : IRequest<Guid>
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}