using System.ComponentModel.DataAnnotations;

namespace EventosAPI.DTOs.Evento
{
    public class EventoCreacionDTO : EventoPatchDTO
    {
        [StringLength(50, MinimumLength = 4, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        public string? CodigoAcceso { get; set; }
    }
}
