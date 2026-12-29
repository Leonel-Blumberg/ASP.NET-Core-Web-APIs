using System.ComponentModel.DataAnnotations;

namespace EventosAPI.Validaciones
{
    public class FechaNoPasadaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateTime fecha)
                return ValidationResult.Success;

            if (fecha < DateTime.Now)
                return new ValidationResult($"El campo {validationContext.DisplayName} no puede ser una fecha pasada.");

            return ValidationResult.Success;
        }
    }
}
