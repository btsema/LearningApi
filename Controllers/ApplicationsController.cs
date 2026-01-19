using Academy.Application.DTOs;
using Academy.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Academy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ApplicationRequestDto request)
    {
        var id = await _applicationService.SubmitApplicationAsync(request);
        return CreatedAtAction(nameof(Post), new { id }, new { ApplicationId = id });
    }
}
