
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Features.Diplomas.AdminCreateDiploma.Requests;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Controllers;

[ApiController]
[Route("api/admin/diplomas")]
public class AdminCreateDiplomaController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminCreateDiplomaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateDiploma(
        [FromBody] CreateDiplomaRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateDiplomaCommand
        {
            Title = request.Title,
            Description = request.Description
        };

        var diplomaId = await _mediator.Send(
            command,
            cancellationToken);

        return Created(
            $"/api/admin/diplomas/{diplomaId}",
            new { id = diplomaId });
    }
}
