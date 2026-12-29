namespace EventosAPI.DTOs.Consulta
{
    public class ConsultaDTO
    {
        public Guid Id { get; set; }
        public int EventoId { get; set; }
        public required string UsuarioId { get; set; }
        public required string Texto { get; set; }
        public DateTime FechaPublicacion { get; set; }
    }
}
