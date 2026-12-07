using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Persistence.Context;
using MediatR;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Handlers;

public class CreateDiplomaHandler : IRequestHandler<CreateDiplomaCommand, Guid>
{
    private readonly AppDbContext _context;

    public CreateDiplomaHandler(AppDbContext context)
    {
        _context = context;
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

        await _context.Diplomas.AddAsync(diploma, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return diploma.Id;
    }
}