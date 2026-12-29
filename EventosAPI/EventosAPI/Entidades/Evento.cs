namespace EventosAPI.Entidades
{
    public class Evento
    {
        public int Id { get; set; }
        public required string Titulo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int Cupo { get; set; }
        public int EdadMinima { get; set; }
        public string? CodigoAccesoHash { get; set; }
        public byte[]? CodigoAccesoSal { get; set; }

        public int LugarId { get; set; }
        public Lugar? Lugar { get; set; }
        public List<Inscripcion> Inscripciones { get; set; } = [];
    }
}
