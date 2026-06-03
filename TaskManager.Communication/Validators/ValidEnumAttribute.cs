using System.ComponentModel.DataAnnotations;

namespace TaskManager.Communication.Validators;

public class ValidEnumAttribute : ValidationAttribute
{
    private readonly Type _enumType;

    public ValidEnumAttribute(Type enumType)
    {
        _enumType = enumType;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null || !Enum.IsDefined(_enumType, value))
            return new ValidationResult($"{validationContext.DisplayName} must be a valid value: {string.Join(", ", Enum.GetNames(_enumType))}.");

        return ValidationResult.Success;
    }
}
