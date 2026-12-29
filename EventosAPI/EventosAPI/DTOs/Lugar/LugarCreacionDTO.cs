using EventosAPI.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace EventosAPI.DTOs.Lugar
{
    public class LugarCreacionDTO
    {
        [Required]
        [StringLength(50, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos.")]
        [PrimeraLetraMayuscula]
        public required string Nombre { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos.")]
        public required string Direccion { get; set; }

        [Range(1, int.MaxValue)]
        public int Capacidad { get; set; }
    }
}
