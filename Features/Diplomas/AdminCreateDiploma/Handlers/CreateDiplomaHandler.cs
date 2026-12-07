
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Handlers;

public class CreateDiplomaHandler : IRequestHandler<CreateDiplomaCommand, Guid>
{
    private readonly IGenericRepository<Diploma, Guid> _diplomaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateDiplomaHandler(
        IGenericRepository<Diploma, Guid> diplomaRepository,
        IUnitOfWork unitOfWork)
    {
        _diplomaRepository = diplomaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(
        CreateDiplomaCommand request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var diploma = new Diploma
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };

        await _diplomaRepository.AddAsync(diploma, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return diploma.Id;
    }
}
