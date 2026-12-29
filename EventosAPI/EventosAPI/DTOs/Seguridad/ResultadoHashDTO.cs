namespace EventosAPI.DTOs.Seguridad
{
    public class ResultadoHashDTO
    {
        public required string Hash { get; set; }
        public required byte[] Sal { get; set; }
    }
}
