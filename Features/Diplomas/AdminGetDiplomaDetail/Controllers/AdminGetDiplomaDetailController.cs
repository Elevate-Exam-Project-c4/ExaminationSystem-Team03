using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Controllers;

[ApiController]
[Route("api/admin/diplomas")]
public class AdminGetDiplomaDetailController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminGetDiplomaDetailController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDiplomaDetail(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new AdminGetDiplomaDetailQuery
        {
            Id = id
        };

        var diploma = await _mediator.Send(query, cancellationToken);

        if (diploma is null)
        {
            return NotFound();
        }

        return Ok(diploma);
    }
}