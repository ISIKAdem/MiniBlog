using System.Security.Cryptography;
using System.Text;

namespace MiniBlog.Helpers;

public static class PasswordHelper
{
    // Şifreyi SHA-256 ile özetler ve büyük harfli hex metin olarak döner.
    // SQL scriptindeki HASHBYTES('SHA2_256', ...) ile aynı sonucu üretir,
    // bu yüzden scriptle eklenen admin/üye hesapları da giriş yapabilir.
    public static string Hash(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
