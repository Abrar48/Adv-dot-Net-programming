using BLL.DTOs;
using System.ComponentModel.DataAnnotations;

namespace BLL.Validations
{
    public class PasswordMatch : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var obj = validationContext.ObjectInstance as UserDTO;

            if (obj != null && value != null)
            {
                if (obj.Password.Equals(value.ToString()))
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult("Password and Confirm Password Mismatch");
        }
    }
}