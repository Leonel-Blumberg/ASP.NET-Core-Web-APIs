using EventosAPI.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace EventosAPI.DTOs.Usuario
{
    public class RegistroUsuarioDTO : CredencialesUsuarioDTO
    {
        [Required]
        [StringLength(50, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos.")]
        [PrimeraLetraMayuscula]
        public required string Nombres { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos.")]
        [PrimeraLetraMayuscula]
        public required string Apellidos { get; set; }

        [Required]
        [FechaNoFutura]
        public DateOnly? FechaNacimiento { get; set; }
    }
}
