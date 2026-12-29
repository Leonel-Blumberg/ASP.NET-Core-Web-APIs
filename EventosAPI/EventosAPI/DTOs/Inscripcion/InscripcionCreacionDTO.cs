using System.ComponentModel.DataAnnotations;

namespace EventosAPI.DTOs.Inscripcion
{
    public class InscripcionCreacionDTO
    {
        [StringLength(50, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos.")]
        public string? CodigoAcceso { get; set; }
    }
}
