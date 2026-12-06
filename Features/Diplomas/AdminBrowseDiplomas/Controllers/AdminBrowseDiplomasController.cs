using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Controllers;

[ApiController]
[Route("api/admin/diplomas")]
public class AdminBrowseDiplomasController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminBrowseDiplomasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> BrowseDiplomas(
        CancellationToken cancellationToken)
    {
        var diplomas = await _mediator.Send(
            new AdminBrowseDiplomasQuery(),
            cancellationToken);

        return Ok(diplomas);
    }
}