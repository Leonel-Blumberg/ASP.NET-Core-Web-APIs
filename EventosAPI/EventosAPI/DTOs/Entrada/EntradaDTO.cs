namespace EventosAPI.DTOs.Entrada
{
    public class EntradaDTO
    {
        public int EventoId { get; set; }
        public required string TituloEvento { get; set; }
        public required string UsuarioId { get; set; }
        public required string NombreCompleto { get; set; }
        public required string Email { get; set; }
    }
}
