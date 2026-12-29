using System.ComponentModel.DataAnnotations;

namespace EventosAPI.DTOs.Usuario
{
    public class EditarClaimDTO
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; }
    }
}
