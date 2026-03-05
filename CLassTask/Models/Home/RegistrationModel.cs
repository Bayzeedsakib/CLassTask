using System.ComponentModel.DataAnnotations;

namespace CLassTask.Models.Home
{
    public class RegistrationModel
    {
        [Required(ErrorMessage ="Name is required")]
        [StringLength(50,MinimumLength = 3)]
        public string Name { get; set; }

        [Required]
        [EmailAddress(ErrorMessage ="Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage ="Gender is required")]
        public string Gender { get; set; }

        [Required]
        public string Department { get; set; }

        [Required]
        public string[] Hobbies { get; set; }

        [Range(1,40,ErrorMessage ="Roll number must be between 1 to 40")]
        public int Roll { get; set; }

    }
}
