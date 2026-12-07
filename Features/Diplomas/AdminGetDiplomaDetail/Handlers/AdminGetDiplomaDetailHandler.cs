
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Handlers;

public class AdminGetDiplomaDetailHandler
    : IRequestHandler<AdminGetDiplomaDetailQuery, AdminDiplomaDetailDto?>
{
    private readonly IGenericRepository<Diploma, Guid> _diplomaRepository;

    public AdminGetDiplomaDetailHandler(
        IGenericRepository<Diploma, Guid> diplomaRepository)
    {
        _diplomaRepository = diplomaRepository;
    }

    public async Task<AdminDiplomaDetailDto?> Handle(
        AdminGetDiplomaDetailQuery request,
        CancellationToken cancellationToken)
    {
        return await _diplomaRepository.GetAll()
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
