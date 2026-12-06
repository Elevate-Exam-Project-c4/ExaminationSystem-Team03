
using exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Controllers;

[ApiController]
[Route("api/admin/diplomas")]
public class AdminDeleteDiplomaController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminDeleteDiplomaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteDiploma(
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteDiplomaCommand
        {
            Id = id
        };

        var result = await _mediator.Send(
            command,
            cancellationToken);

        return result switch
        {
            DeleteDiplomaResult.Deleted => NoContent(),

            DeleteDiplomaResult.NotFound => NotFound(),

            DeleteDiplomaResult.HasActiveEnrollments => Conflict(),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
