using System.ComponentModel.DataAnnotations;
using CourseCatalogMini.Web.Validation;

namespace CourseCatalogMini.Web.ViewModels.Courses
{
    public class CoursesCreateViewModel
    {
        [Required(ErrorMessage = "Въведете име на курса.")]
        [StringLength(
            150,
            ErrorMessage = "Името може да е до 150 символа.")]
        [Display(Name = "Име на курса")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Въведете преподавател.")]
        [StringLength(
            100,
            ErrorMessage = "Името на преподавателя може да е до 100 символа.")]
        [Display(Name = "Преподавател")]
        public string Teacher { get; set; } = "";

        [Required(ErrorMessage = "Изберете категория.")]
        [StringLength(
            50,
            ErrorMessage = "Категорията може да е до 50 символа.")]
        [AllowedCourseCategory]
        [Display(Name = "Категория")]
        public string Category { get; set; } = "";

        [Range(
            1,
            int.MaxValue,
            ErrorMessage = "Продължителността трябва да е положително цяло число.")]
        [Display(Name = "Продължителност в часове")]
        public int DurationHours { get; set; }

        [Required(ErrorMessage = "Въведете описание.")]
        [StringLength(
            1000,
            ErrorMessage = "Описанието може да е до 1000 символа.")]
        [Display(Name = "Описание")]
        public string Description { get; set; } = "";
    }
}