namespace EventosAPI.DTOs.Inscripcion
{
    public class InscriptoDTO
    {
        public required string UsuarioId { get; set; }
        public required string NombreCompleto { get; set; }
        public required string Email { get; set; }
        public DateTime FechaInscripcion { get; set; }
    }
}
