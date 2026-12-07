using CourseCatalogMini.Services.DTOs.Courses;

namespace CourseCatalogMini.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseListDto>> GetAll(
            string? search,
            string? category);

        Task<bool> CourseExists(
            string name,
            string teacher,
            string category);

        void AddCourse(CourseCreateDto model);
    }
}