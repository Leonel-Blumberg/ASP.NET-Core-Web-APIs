using System.ComponentModel.DataAnnotations;

namespace EventosAPI.DTOs.Usuario
{
    public class CredencialesUsuarioDTO
    {
        [Required]
        [EmailAddress]
        [StringLength(256, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos.")]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
