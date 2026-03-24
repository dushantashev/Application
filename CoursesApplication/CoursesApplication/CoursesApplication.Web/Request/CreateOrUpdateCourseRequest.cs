using CoursesApplication.Domain.Enums;

namespace CoursesApplication.Web.Request;


public record CreateOrUpdateCourseRequest
    (
        Guid Id,
        string Title,
        string Description,
        int Ects,
        Category Category,
        Guid SemesterId
);