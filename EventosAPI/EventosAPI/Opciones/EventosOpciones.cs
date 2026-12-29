using System.ComponentModel.DataAnnotations;

namespace EventosAPI.Opciones
{
    public class EventosOpciones
    {
        public const string Seccion = "Eventos";

        public bool Mantenimiento { get; set; }

        [Range(1, 100)]
        public int MaximoInscripciones { get; set; }

        [Range(1, 10080)]
        public int MinutosInvitacion { get; set; }

        [Range(1, 720)]
        public int HorasToken { get; set; }
    }
}
