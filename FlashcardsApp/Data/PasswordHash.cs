using System.Security.Cryptography;
using System.Text;

namespace FlashcardsApp;

internal static class PasswordHash
{
    private const string Prefix = "pbkdf2-sha256-v1";
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;
    public const int ColumnSize = 128;

    public static string Create(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] key = Derive(password, salt);
        return $"{Prefix}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
    }

    public static bool IsLegacy(string stored) => stored.Length == KeySize * 2;

    public static bool Verify(string stored, string username, string password)
    {
        if (IsLegacy(stored))
            return VerifyLegacy(stored, username, password);

        var parts = stored.Split('$');
        if (parts.Length != 3 || parts[0] != Prefix) return false;

        Span<byte> salt = stackalloc byte[SaltSize];
        Span<byte> key = stackalloc byte[KeySize];
        if (!Convert.TryFromBase64String(parts[1], salt, out int saltLength) || saltLength != SaltSize ||
            !Convert.TryFromBase64String(parts[2], key, out int keyLength) || keyLength != KeySize)
            return false;

        return CryptographicOperations.FixedTimeEquals(key, Derive(password, salt));
    }

    private static byte[] Derive(string password, ReadOnlySpan<byte> salt)
        => Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);

    // Tương thích với tài khoản được tạo trước khi có PBKDF2.
    private static bool VerifyLegacy(string stored, string username, string password)
    {
        Span<byte> key = stackalloc byte[KeySize];
        if (Convert.FromHexString(stored.AsSpan(), key, out _, out _) != System.Buffers.OperationStatus.Done)
            return false;

        string invariant = username.ToLowerInvariant();
        if (CryptographicOperations.FixedTimeEquals(key, LegacyKey(invariant, password))) return true;

        string local = username.ToLower();
        return local != invariant && CryptographicOperations.FixedTimeEquals(key, LegacyKey(local, password));
    }

    private static byte[] LegacyKey(string username, string password)
        => SHA256.HashData(Encoding.UTF8.GetBytes($"{username}:{password}"));
}
