using System.ComponentModel.DataAnnotations;

namespace CLassTask.Models.Home
{
    public class LoginModel
    {
        [Required(ErrorMessage ="Name is required")]
        [StringLength(15,MinimumLength =3, ErrorMessage ="Name must be within 3 to 15 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Pass is required")]
        [StringLength(7,MinimumLength =4, ErrorMessage ="Pass length 4 to 7")]

        public string Pass { get; set; }
    }
}

