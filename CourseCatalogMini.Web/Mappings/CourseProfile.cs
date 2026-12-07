using AutoMapper;
using CourseCatalogMini.Services.DTOs.Courses;
using CourseCatalogMini.Web.ViewModels.Courses;

namespace CourseCatalogMini.Web.Mappings
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<CoursesCreateViewModel, CourseCreateDto>()
                .ReverseMap();
        }
    }
}