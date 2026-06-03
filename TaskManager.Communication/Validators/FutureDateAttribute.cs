using System.ComponentModel.DataAnnotations;

namespace TaskManager.Communication.Validators;

public class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime date && date.Date < DateTime.UtcNow.Date)
            return new ValidationResult("DueDate cannot be in the past.");

        return ValidationResult.Success;
    }
}
