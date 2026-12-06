
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Features.Diplomas.AdminUpdateDiploma.Requests;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Controllers;

[ApiController]
[Route("api/admin/diplomas")]
public class AdminUpdateDiplomaController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminUpdateDiplomaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateDiploma(
        Guid id,
        [FromBody] UpdateDiplomaRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateDiplomaCommand
        {
            Id = id,
            Title = request.Title,
            Description = request.Description
        };

        var updated = await _mediator.Send(
            command,
            cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }
}
