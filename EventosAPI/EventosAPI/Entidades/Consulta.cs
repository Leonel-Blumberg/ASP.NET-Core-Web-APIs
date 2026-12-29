namespace EventosAPI.Entidades
{
    public class Consulta
    {
        public Guid Id { get; set; }
        public int EventoId { get; set; }
        public required string UsuarioId { get; set; }
        public required string Texto { get; set; }
        public DateTime FechaPublicacion { get; set; }
    }
}
