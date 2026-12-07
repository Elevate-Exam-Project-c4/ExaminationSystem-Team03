using exam_system.Features.Diplomas.AdminGetDiplomaDetail.DTOs;
using MediatR;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;

public class AdminGetDiplomaDetailQuery
    : IRequest<AdminDiplomaDetailDto?>
{
    public Guid Id { get; set; }
}