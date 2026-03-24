using CoursesApplication.Domain.Models;
using CoursesApplication.Web.Response;

namespace CoursesApplication.Web.Extensions;

public static class EnrollmentMappingExtensions
{
    public static EnrollmentResponse ToResponse(this Enrollment e)
    {
        return new EnrollmentResponse(
            e.Id,
            e.UserId,
            $"{e.User.FirstName} {e.User.LastName}",
            e.EnrolledAt
            );
    }
    public static List<EnrollmentResponse> ToResponse(this List<Enrollment> events)
    {
        
        return events.Select(x => x.ToResponse()).ToList();
    }
    
    
    

}