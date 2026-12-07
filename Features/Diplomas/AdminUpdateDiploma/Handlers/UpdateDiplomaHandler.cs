
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Handlers;

public class UpdateDiplomaHandler
    : IRequestHandler<UpdateDiplomaCommand, bool>
{
    private readonly IGenericRepository<Diploma, Guid> _diplomaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDiplomaHandler(
        IGenericRepository<Diploma, Guid> diplomaRepository,
        IUnitOfWork unitOfWork)
    {
        _diplomaRepository = diplomaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        UpdateDiplomaCommand request,
        CancellationToken cancellationToken)
    {
        var diploma = await _diplomaRepository.GetAll()
            .FirstOrDefaultAsync(
                diploma => diploma.Id == request.Id,
                cancellationToken);

        if (diploma is null)
        {
            return false;
        }

        diploma.Title = request.Title.Trim();

        diploma.Description = string.IsNullOrWhiteSpace(request.Description)
            ? null
            : request.Description.Trim();

        diploma.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
