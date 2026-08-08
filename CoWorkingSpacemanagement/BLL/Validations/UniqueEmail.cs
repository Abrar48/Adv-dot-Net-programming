using DAL.EF;
using System.ComponentModel.DataAnnotations;

namespace BLL.Validations
{
    public class UniqueEmail : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var db = (CoWorkingDbContext)validationContext.GetService(typeof(CoWorkingDbContext));

            if (value != null)
            {
                var user = (from u in db.Users
                            where u.Email.Equals(value.ToString())
                            select u).SingleOrDefault();

                if (user == null)
                {
                    return ValidationResult.Success;
                }

                return new ValidationResult("Email already exists");
            }

            return new ValidationResult("Email is required");
        }
    }
}