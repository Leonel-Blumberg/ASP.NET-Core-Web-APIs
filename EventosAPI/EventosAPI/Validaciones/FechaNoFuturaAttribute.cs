using System.ComponentModel.DataAnnotations;

namespace EventosAPI.Validaciones
{
    public class FechaNoFuturaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateOnly fecha)
                return ValidationResult.Success;

            if (fecha > DateOnly.FromDateTime(DateTime.Now))
                return new ValidationResult($"El campo {validationContext.DisplayName} no puede ser una fecha futura.");

            return ValidationResult.Success;
        }
    }
}
