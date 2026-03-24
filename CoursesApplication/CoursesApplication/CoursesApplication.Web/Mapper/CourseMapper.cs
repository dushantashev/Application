using CoursesApplication.Service.Interface;
using CoursesApplication.Web.Extensions;
using CoursesApplication.Web.Request;
using CoursesApplication.Web.Response;

namespace CoursesApplication.Web.Mapper;

public class CourseMapper
{
    private readonly ICourseService _service;
    
    public CourseMapper(ICourseService service)
    {
        _service = service;
    }

    public async Task<CourseResponse> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            throw new Exception("Course not found");
        }
      
        return result.ToResponse();

    }
    public async Task<List<CourseResponse>> GetAll()
    {
        var result = await _service.GetAllAsync();
        return result.ToResponse();
    }
    
    public async Task<CourseResponse> Create(CreateOrUpdateCourseRequest request)
    {
        var course = await _service.InsertAsync(request.ToDto());
        return course.ToResponse();
    }

    
    public async Task<CourseResponse> Update(Guid id, CreateOrUpdateCourseRequest request)
    {
        var course = await _service.UpdateAsync(id, request.ToDto());
        return course.ToResponse();
    }

    
    public async Task<CourseResponse> Delete(Guid id)
    {
        var course = await _service.DeleteAsync(id);
        return course.ToResponse();
    }

    
    public async Task<PaginatedResponse<CourseWithEnrollmentsResponse>> GetPaged(int pageNumber, int pageSize)
    {
        var result = await _service.GetAllPagedAsync(pageNumber, pageSize);
        return result.ToResponse();
    }

}