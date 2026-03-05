using CLassTask.CustomValidations;
using CLassTask.CustomValidations.CLassTask.CustomValidations;
using System.ComponentModel.DataAnnotations;

namespace CLassTask.Models
{
    public class StudentForm
    {
        [Required]
        [RegularExpression(@"^[A-Za-z .-]+$",ErrorMessage = "Name can only letter,space,dash,dot.")]
        public string Name { get; set; }

        [Required]
        [RegularExpression(@"^\d{2}-\d{5}-\d$", ErrorMessage = "Id must be in format xx-xxxxx-x")]
        public string Id { get; set; }

        [MinimumAge(20, ErrorMessage = "You must be at least 20 years old.")]
        public DateTime DOB { get; set; }

        [Required]
        [RegularExpression(@"^\d{2}-\d{5}-\d@student\.aiub\.edu$", ErrorMessage = "Email must be like xx-xxxxx-x@student.aiub.edu")]
        [AiubEmail]
        public string Email { get; set; }
    }
}
