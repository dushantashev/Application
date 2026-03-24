using CoursesApplication.Domain.Enums;

namespace CoursesApplication.Domain.Dto;

public record CourseDto(
    string Title,
    string Description,
    int Ects,
    Category Category,
    Guid SemesterId
);