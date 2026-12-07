
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Handlers;

public class UpdateDiplomaHandler
    : IRequestHandler<UpdateDiplomaCommand, bool>
{
    private readonly AppDbContext _context;

    public UpdateDiplomaHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        UpdateDiplomaCommand request,
        CancellationToken cancellationToken)
    {
        var diploma = await _context.Diplomas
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

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
