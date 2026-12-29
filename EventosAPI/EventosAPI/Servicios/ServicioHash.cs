using EventosAPI.DTOs.Seguridad;
using EventosAPI.Interfaces;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

namespace EventosAPI.Servicios
{
    public class ServicioHash : IServicioHash
    {
        public ResultadoHashDTO Hash(string texto)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(16);
            return Hash(texto, sal);
        }

        public ResultadoHashDTO Hash(string texto, byte[] sal)
        {
            byte[] hash = KeyDerivation.Pbkdf2(texto, sal, KeyDerivationPrf.HMACSHA256, iterationCount: 600_000, numBytesRequested: 32);
            return new ResultadoHashDTO { Hash = Convert.ToBase64String(hash), Sal = sal };
        }
    }
}
