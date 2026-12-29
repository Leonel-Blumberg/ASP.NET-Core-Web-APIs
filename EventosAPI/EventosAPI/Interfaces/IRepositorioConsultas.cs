using EventosAPI.Entidades;

namespace EventosAPI.Interfaces
{
    public interface IRepositorioConsultas
    {
        IReadOnlyCollection<Consulta> ObtenerConsultasPorEvento(int eventoId);
        Consulta? ObtenerConsultaPorId(Guid id);
        Consulta Agregar(Consulta consulta);
        bool Eliminar(Guid id);
    }
}
