
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Handlers;

public class DeleteDiplomaHandler
    : IRequestHandler<DeleteDiplomaCommand, DeleteDiplomaResult>
{
    private readonly IGenericRepository<Diploma, Guid> _diplomaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDiplomaHandler(
        IGenericRepository<Diploma, Guid> diplomaRepository,
        IUnitOfWork unitOfWork)
    {
        _diplomaRepository = diplomaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<DeleteDiplomaResult> Handle(
        DeleteDiplomaCommand request,
        CancellationToken cancellationToken)
    {
        var diploma = await _diplomaRepository.GetAll()
            .FirstOrDefaultAsync(
                diploma => diploma.Id == request.Id,
                cancellationToken);

        if (diploma is null)
        {
            return DeleteDiplomaResult.NotFound;
        }

        var hasActiveEnrollments = await _diplomaRepository.GetAll()
            .AnyAsync(
                diploma => diploma.Id == request.Id &&
                    diploma.Enrollments.Any(
                        enrollment => !enrollment.IsDeleted),
                cancellationToken);

        if (hasActiveEnrollments)
        {
            return DeleteDiplomaResult.HasActiveEnrollments;
        }

        var now = DateTime.UtcNow;

        diploma.IsDeleted = true;
        diploma.DeletedAt = now;
        diploma.UpdatedAt = now;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return DeleteDiplomaResult.Deleted;
    }
}
