namespace EventosAPI.Entidades
{
    public class Inscripcion
    {
        public int EventoId { get; set; }
        public required string UsuarioId { get; set; }
        public DateTime FechaInscripcion { get; set; }
        public Evento? Evento { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
