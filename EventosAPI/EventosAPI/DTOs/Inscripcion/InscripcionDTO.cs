namespace EventosAPI.DTOs.Inscripcion
{
    public class InscripcionDTO
    {
        public int EventoId { get; set; }
        public required string TituloEvento { get; set; }
        public DateTime FechaInscripcion { get; set; }
    }
}
