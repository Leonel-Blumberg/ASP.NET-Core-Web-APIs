namespace EventosAPI.DTOs.Lugar
{
    public class LugarDTO
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Direccion { get; set; }
        public int Capacidad { get; set; }
    }
}
