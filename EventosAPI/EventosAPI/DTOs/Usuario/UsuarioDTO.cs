namespace EventosAPI.DTOs.Usuario
{
    public class UsuarioDTO
    {
        public required string Id { get; set; }
        public required string Email { get; set; }
        public required string Nombres { get; set; }
        public required string Apellidos { get; set; }
        public DateOnly FechaNacimiento { get; set; }
    }
}
