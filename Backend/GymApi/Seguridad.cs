using System.Security.Cryptography;
using System.Text;

namespace GymApi;

public static class Seguridad
{
    private static readonly byte[] Sal = Encoding.UTF8.GetBytes("fortis-gym-sal-fija");

    public static string Hash(string clave) =>
        Convert.ToHexString(Rfc2898DeriveBytes.Pbkdf2(clave, Sal, 100_000, HashAlgorithmName.SHA256, 32));
}
