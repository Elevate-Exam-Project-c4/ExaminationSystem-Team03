
using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;
using MediatR;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;

public class AdminBrowseDiplomasQuery
    : IRequest<IReadOnlyList<AdminDiplomaListItemDto>>
{
}
