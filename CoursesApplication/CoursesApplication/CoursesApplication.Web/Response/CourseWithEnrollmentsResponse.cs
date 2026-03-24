using CoursesApplication.Domain.Enums;

namespace CoursesApplication.Web.Response;

public record CourseWithEnrollmentsResponse
(
   
    string Title,
    string Description,
    int Ects,
    Category Category,
    Guid SemesterId,
    string SemesterName,
    List<EnrollmentResponse> Enrollments
    
    );