using System.Security.Cryptography;
using System.Text;

namespace YSTECH.HR.Biz.Security;

/// <summary>
/// 레거시 DB(dbo.syusr01t.password varbinary) 규격에 맞춘 UTF-8 SHA-256 해싱 및 상수 시간 비교 유틸리티
/// </summary>
public static class PasswordHasher
{
  public static byte[] Hash(string plainPassword)
  {
    ArgumentNullException.ThrowIfNull(plainPassword);
    return SHA256.HashData(Encoding.UTF8.GetBytes(plainPassword));
  }

  public static bool Verify(string plainPassword, byte[]? storedHash)
  {
    if (string.IsNullOrEmpty(plainPassword) || storedHash is null || storedHash.Length == 0)
    {
      return false;
    }

    byte[] inputHash = Hash(plainPassword);
    return CryptographicOperations.FixedTimeEquals(storedHash, inputHash);
  }
}
