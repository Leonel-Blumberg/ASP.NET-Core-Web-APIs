using EventosAPI.DTOs.Lugar;

namespace EventosAPI.DTOs.Evento
{
    public class EventoConLugarDTO : EventoDTO
    {
        public LugarDTO? Lugar { get; set; }
    }
}
