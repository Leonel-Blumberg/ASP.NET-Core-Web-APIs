using EventosAPI.Entidades;
using EventosAPI.Interfaces;

namespace EventosAPI.Repositorios
{
    public class RepositorioConsultasEnMemoria : IRepositorioConsultas
    {
        private readonly Lock candado = new();
        private readonly List<Consulta> consultas = [];

        public IReadOnlyCollection<Consulta> ObtenerConsultasPorEvento(int eventoId)
        {
            lock (candado)
                return [.. consultas.Where(x => x.EventoId == eventoId)];
        }

        public Consulta? ObtenerConsultaPorId(Guid id)
        {
            lock (candado)
                return consultas.FirstOrDefault(x => x.Id == id);
        }

        public Consulta Agregar(Consulta consulta)
        {
            lock (candado)
            {
                consulta.Id = Guid.NewGuid();

                consultas.Add(consulta);
                return consulta;
            }
        }

        public bool Eliminar(Guid id)
        {
            lock (candado)
                return consultas.RemoveAll(x => x.Id == id) > 0;
        }
    }
}
