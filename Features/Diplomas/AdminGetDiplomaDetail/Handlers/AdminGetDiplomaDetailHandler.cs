using exam_system.Features.Diplomas.AdminGetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Handlers;

public class AdminGetDiplomaDetailHandler
    : IRequestHandler<AdminGetDiplomaDetailQuery, AdminDiplomaDetailDto?>
{
    private readonly AppDbContext _context;

    public AdminGetDiplomaDetailHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AdminDiplomaDetailDto?> Handle(
        AdminGetDiplomaDetailQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.Diplomas
            .AsNoTracking()
            .Where(diploma => diploma.Id == request.Id)
            .Select(diploma => new AdminDiplomaDetailDto
            {
                Id = diploma.Id,
                Title = diploma.Title,
                Description = diploma.Description
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}