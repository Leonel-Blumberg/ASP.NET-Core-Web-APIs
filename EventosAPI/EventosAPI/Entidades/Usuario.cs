using Microsoft.AspNetCore.Identity;

namespace EventosAPI.Entidades
{
    public class Usuario : IdentityUser
    {
        public required string Nombres { get; set; }
        public required string Apellidos { get; set; }
        public DateOnly FechaNacimiento { get; set; }
        public List<Inscripcion> Inscripciones { get; set; } = [];
    }
}
