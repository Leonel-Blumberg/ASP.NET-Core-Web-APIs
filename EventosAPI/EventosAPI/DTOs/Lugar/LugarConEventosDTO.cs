using EventosAPI.DTOs.Evento;

namespace EventosAPI.DTOs.Lugar
{
    public class LugarConEventosDTO : LugarDTO
    {
        public List<EventoDTO> Eventos { get; set; } = [];
    }
}
