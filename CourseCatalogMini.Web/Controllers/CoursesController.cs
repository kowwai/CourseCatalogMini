using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using CourseCatalogMini.Services.DTOs.Courses;
using CourseCatalogMini.Services.Interfaces;
using CourseCatalogMini.Web.ViewModels.Courses;

namespace CourseCatalogMini.Web.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IMapper _mapper;

        public CoursesController(
            ICourseService courseService,
            IMapper mapper)
        {
            _courseService = courseService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(
            string? search,
            string? category)
        {
            var model = new CoursesIndexViewModel
            {
                Courses = await _courseService.GetAll(
                    search, category),

                Search = search,
                Category = category
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CoursesCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CoursesCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool exists = await _courseService.CourseExists(
                model.Name,
                model.Teacher,
                model.Category);

            if (exists)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Вече има курс със същото име, преподавател и категория.");

                return View(model);
            }

            var dto = _mapper.Map<CourseCreateDto>(model);

            _courseService.AddCourse(dto);

            return RedirectToAction(nameof(Index));
        }
    }
}