
using exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Handlers;

public class DeleteDiplomaHandler
    : IRequestHandler<DeleteDiplomaCommand, DeleteDiplomaResult>
{
    private readonly AppDbContext _context;

    public DeleteDiplomaHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DeleteDiplomaResult> Handle(
        DeleteDiplomaCommand request,
        CancellationToken cancellationToken)
    {
        var diploma = await _context.Diplomas
            .FirstOrDefaultAsync(
                diploma => diploma.Id == request.Id,
                cancellationToken);

        if (diploma is null)
        {
            return DeleteDiplomaResult.NotFound;
        }

        var hasActiveEnrollments = await _context.Enrollments
            .AnyAsync(
                enrollment => enrollment.DiplomaId == request.Id,
                cancellationToken);

        if (hasActiveEnrollments)
        {
            return DeleteDiplomaResult.HasActiveEnrollments;
        }

        var now = DateTime.UtcNow;

        diploma.IsDeleted = true;
        diploma.DeletedAt = now;
        diploma.UpdatedAt = now;

        await _context.SaveChangesAsync(cancellationToken);

        return DeleteDiplomaResult.Deleted;
    }
}
