using Academy.Application.DTOs;
using Academy.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Academy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseReadService _courseService;

    public CoursesController(ICourseReadService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> Get()
    {
        return Ok(await _courseService.GetAllCoursesAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDto>> GetById(Guid id)
    {
        var course = await _courseService.GetCourseByIdAsync(id);
        if (course == null) return NotFound();
        return Ok(course);
    }
}
