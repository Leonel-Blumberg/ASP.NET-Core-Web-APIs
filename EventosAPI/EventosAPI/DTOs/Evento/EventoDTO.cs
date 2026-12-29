namespace EventosAPI.DTOs.Evento
{
    public class EventoDTO
    {
        public int Id { get; set; }
        public required string Titulo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int Cupo { get; set; }
        public int EdadMinima { get; set; }
        public bool EsPrivado { get; set; }
        public int LugarId { get; set; }
    }
}
