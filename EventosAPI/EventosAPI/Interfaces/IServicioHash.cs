using EventosAPI.DTOs.Seguridad;

namespace EventosAPI.Interfaces
{
    public interface IServicioHash
    {
        ResultadoHashDTO Hash(string texto);
        ResultadoHashDTO Hash(string texto, byte[] sal);
    }
}
