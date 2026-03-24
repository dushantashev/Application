using CoursesApplication.Service.Interface;
using CoursesApplication.Web.Mapper;
using CoursesApplication.Web.Request;
using Microsoft.AspNetCore.Mvc;

namespace CoursesApplication.Web.Controllers;

[ApiController]
[Route("api/courses")]
public class CourseController : ControllerBase
{
  private readonly CourseMapper _mapper;

  public CourseController(CourseMapper mapper)
  {
    _mapper = mapper;
  }

 
  [HttpGet("{id}")]
  public async Task<IActionResult> GetById(Guid id)
  {
    return Ok(await _mapper.GetById(id));
  }


  [HttpGet]
  public async Task<IActionResult> GetAll(
    [FromQuery] string? category,
    [FromQuery] int? pageNumber,
    [FromQuery] int? pageSize)
  {
  
    if (pageNumber.HasValue && pageSize.HasValue)
    {
      return Ok(await _mapper.GetPaged(pageNumber.Value, pageSize.Value));
    }

 
    if (!string.IsNullOrEmpty(category))
    {
      var all = await _mapper.GetAll();
      return Ok(all.Where(c => c.Category.ToString().ToLower() == category.ToLower()));
    }


    return Ok(await _mapper.GetAll());
  }

 
  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateOrUpdateCourseRequest request)
  {
    return Ok(await _mapper.Create(request));
  }


  [HttpPut("{id}")]
  public async Task<IActionResult> Update(Guid id, [FromBody] CreateOrUpdateCourseRequest request)
  {
    return Ok(await _mapper.Update(id, request));
  }


  [HttpDelete("{id}")]
  public async Task<IActionResult> Delete(Guid id)
  {
    return Ok(await _mapper.Delete(id));
  }
}