using System.ComponentModel.DataAnnotations;

namespace EventosAPI.DTOs.Entrada
{
    public class EntradaValidacionDTO
    {
        [Required]
        public required string CodigoEntrada { get; set; }
    }
}
