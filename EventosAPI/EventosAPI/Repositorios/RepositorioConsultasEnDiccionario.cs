using EventosAPI.Entidades;
using EventosAPI.Interfaces;

namespace EventosAPI.Repositorios
{
    public class RepositorioConsultasEnDiccionario : IRepositorioConsultas
    {
        private readonly Lock candado = new();
        private readonly Dictionary<Guid, Consulta> consultas = [];

        public IReadOnlyCollection<Consulta> ObtenerConsultasPorEvento(int eventoId)
        {
            lock (candado)
                return [.. consultas.Values.Where(x => x.EventoId == eventoId).OrderBy(x => x.FechaPublicacion)];
        }

        public Consulta? ObtenerConsultaPorId(Guid id)
        {
            lock (candado)
                return consultas.GetValueOrDefault(id);
        }

        public Consulta Agregar(Consulta consulta)
        {
            lock (candado)
            {
                consulta.Id = Guid.NewGuid();

                consultas.Add(consulta.Id, consulta);
                return consulta;
            }
        }

        public bool Eliminar(Guid id)
        {
            lock (candado)
                return consultas.Remove(id);
        }
    }
}
