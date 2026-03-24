using CoursesApplication.Domain.Dto;
using CoursesApplication.Domain.Models;
using CoursesApplication.Web.Request;
using CoursesApplication.Web.Response;
using System.Linq;
namespace CoursesApplication.Web.Extensions;

public static class CourseMappingExtensions
{
    public static CourseResponse ToResponse(this Course c)
    {
        return new CourseResponse(
            c.Id,
            c.Title,
            c.Description,
            c.Ects,
            c.Category,
            c.SemesterId,
            c.Semester.Name
        );
    }

    public static CourseWithEnrollmentsResponse ToWithEnrollmentsResponse(this Course c)
    {
        return new CourseWithEnrollmentsResponse(
            
            c.Title,
            c.Description,
            c.Ects,
            c.Category,
            c.SemesterId,
            c.Semester.Name,
            c.Enrollments.ToList().ToResponse()
        );
    }

    public static List<CourseResponse> ToResponse(this List<Course> list)
    {
        return list.Select(c => c.ToResponse()).ToList();
    }

    public static CourseDto ToDto(this CreateOrUpdateCourseRequest req)
    {
        return new CourseDto(
            req.Title,
            req.Description,
            req.Ects,
            req.Category,
            req.SemesterId
        );
    }

    public static PaginatedResponse<CourseWithEnrollmentsResponse> ToResponse(this PaginatedResult<Course> result)
    {
        return new PaginatedResponse<CourseWithEnrollmentsResponse>
        {
            Items = result.Items.Select(c => c.ToWithEnrollmentsResponse()).ToList(),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalPages = result.TotalPages
        };
    }
    
}
// Guid Id,
// string Title,
// string Description,
// int Ects,
// Category Category,
// Guid SemesterId,
// string SemesterName