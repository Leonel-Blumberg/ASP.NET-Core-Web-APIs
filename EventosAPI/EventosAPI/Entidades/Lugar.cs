namespace EventosAPI.Entidades
{
    public class Lugar
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Direccion { get; set; }
        public int Capacidad { get; set; }
        public List<Evento> Eventos { get; set; } = [];
    }
}
