using System.ComponentModel.DataAnnotations;

namespace CourseCatalogMini.Web.Validation
{
    public class AllowedCourseCategoryAttribute : ValidationAttribute
    {
        public static readonly string[] AllowedValues =
        {
            "Програмиране",
            "Езици",
            "Дизайн",
            "Бизнес",
            "Други"
        };

        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value == null ||
                string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            string category = value.ToString()!;

            foreach (string allowedCategory in AllowedValues)
            {
                if (category == allowedCategory)
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult(
                "Изберете категория от разрешения списък.");
        }
    }
}