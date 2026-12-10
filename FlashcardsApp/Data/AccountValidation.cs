namespace FlashcardsApp;

internal static class AccountValidation
{
    public const int UsernameMaxLength = 20;
    public const int PasswordMaxLength = 50;

    public static string? UsernameError(string username)
    {
        if (username.Length is < 3 or > UsernameMaxLength)
            return "Tên đăng nhập phải có từ 3 đến 20 ký tự.";

        return username.Any(c => !char.IsAsciiLetterOrDigit(c))
            ? "Tên đăng nhập chỉ dùng chữ cái không dấu và số."
            : null;
    }

    public static string? PasswordError(string password) => password.Length switch
    {
        < 6 => "Mật khẩu cần ít nhất 6 ký tự.",
        > PasswordMaxLength => "Mật khẩu tối đa 50 ký tự.",
        _ when string.IsNullOrWhiteSpace(password) => "Mật khẩu cần có ký tự khác khoảng trắng.",
        _ => null
    };
}
