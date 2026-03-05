using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace CLassTask.CustomValidations
{
    using System;
    using System.ComponentModel.DataAnnotations;

    namespace CLassTask.CustomValidations
    {
        public class MinimumAgeAttribute : ValidationAttribute
        {
            private readonly int _minimumAge;

            public MinimumAgeAttribute(int minimumAge)
            {
                _minimumAge = minimumAge;
            }

            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                if (value is DateTime date)
                {
                    if (date > DateTime.Now)
                    {
                        return new ValidationResult("Date of birth cannot be in the future.");
                    }

                    int age = DateTime.Now.Year - date.Year;

                    if (date.Date > DateTime.Now.AddYears(-age))
                    {
                        age--;
                    }

                    if (age < _minimumAge)
                    {
                        return new ValidationResult($"Minimum age must be {_minimumAge} years.");
                    }

                    return ValidationResult.Success;
                }

                return new ValidationResult("Invalid date.");
            }
        }
    }
}    