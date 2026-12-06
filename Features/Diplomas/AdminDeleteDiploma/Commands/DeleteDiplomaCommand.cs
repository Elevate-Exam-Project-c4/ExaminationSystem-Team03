
using MediatR;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;

public class DeleteDiplomaCommand : IRequest<DeleteDiplomaResult>
{
    public Guid Id { get; set; }
}

public enum DeleteDiplomaResult
{
    Deleted,
    NotFound,
    HasActiveEnrollments
}
