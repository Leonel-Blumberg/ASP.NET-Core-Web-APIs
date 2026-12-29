using System.ComponentModel.DataAnnotations;

namespace EventosAPI.DTOs.Consulta
{
    public class ConsultaCreacionDTO
    {
        [Required]
        [StringLength(250, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos.")]
        public required string Texto { get; set; }
    }
}
