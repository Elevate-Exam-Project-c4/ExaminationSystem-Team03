
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Handlers;

public class AdminBrowseDiplomasHandler
    : IRequestHandler<AdminBrowseDiplomasQuery,
        IReadOnlyList<AdminDiplomaListItemDto>>
{
    private readonly IGenericRepository<Diploma, Guid> _diplomaRepository;

    public AdminBrowseDiplomasHandler(
        IGenericRepository<Diploma, Guid> diplomaRepository)
    {
        _diplomaRepository = diplomaRepository;
    }

    public async Task<IReadOnlyList<AdminDiplomaListItemDto>> Handle(
        AdminBrowseDiplomasQuery request,
        CancellationToken cancellationToken)
    {
        return await _diplomaRepository.GetAll()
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
