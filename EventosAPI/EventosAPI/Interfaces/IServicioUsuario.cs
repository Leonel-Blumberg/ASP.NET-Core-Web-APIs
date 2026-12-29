using EventosAPI.Entidades;

namespace EventosAPI.Interfaces
{
    public interface IServicioUsuario
    {
        Task<Usuario?> ObtenerUsuario();
    }
}
