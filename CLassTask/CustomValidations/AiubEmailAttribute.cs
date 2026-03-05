using System;
using System.ComponentModel.DataAnnotations;

namespace CLassTask.CustomValidations
{
    public class AiubEmailAttribute:ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var model = validationContext.ObjectInstance;
            var idProperty = model.GetType().GetProperty("Id");
            
            if(idProperty == null)
            {
                return new ValidationResult("Id not found");
            }

            var idValue = idProperty?.GetValue(model)?.ToString();
            var emailValue = value?.ToString();
            if (string.IsNullOrEmpty(idValue) || string.IsNullOrEmpty(emailValue))
            {
                return ValidationResult.Success;
            }

            string expectedEmail = idValue + "@student.aiub.edu";
            if(!emailValue.Equals(expectedEmail, StringComparison.OrdinalIgnoreCase))
            {
                return new ValidationResult("Email must match Id@student.aiub.edu format.");
            }

            return ValidationResult.Success;
        }
    }
}
