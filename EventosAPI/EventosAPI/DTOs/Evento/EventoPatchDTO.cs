using EventosAPI.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace EventosAPI.DTOs.Evento
{
    public class EventoPatchDTO : IValidatableObject
    {
        [Required]
        [StringLength(100, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos.")]
        [PrimeraLetraMayuscula]
        public required string Titulo { get; set; }

        [FechaNoPasada]
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        [Range(1, int.MaxValue)]
        public int Cupo { get; set; }

        [Range(0, 120)]
        public int EdadMinima { get; set; }

        public int LugarId { get; set; }

        // Validaciones
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FechaFin <= FechaInicio)
                yield return new ValidationResult("La fecha de fin del evento debe ser posterior a la fecha de inicio.", [nameof(FechaInicio), nameof(FechaFin)]);
        }
    }
}
