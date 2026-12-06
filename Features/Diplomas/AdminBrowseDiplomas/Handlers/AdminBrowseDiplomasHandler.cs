
using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Handlers;

public class AdminBrowseDiplomasHandler
    : IRequestHandler<AdminBrowseDiplomasQuery,
        IReadOnlyList<AdminDiplomaListItemDto>>
{
    private readonly AppDbContext _context;

    public AdminBrowseDiplomasHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AdminDiplomaListItemDto>> Handle(
        AdminBrowseDiplomasQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.Diplomas
            .AsNoTracking()
            .OrderBy(diploma => diploma.Title)
            .Select(diploma => new AdminDiplomaListItemDto
            {
                Id = diploma.Id,
                Title = diploma.Title,
                Description = diploma.Description
            })
            .ToListAsync(cancellationToken);
    }
}
