namespace FlashcardsApp;

// Một tài khoản, ứng với một dòng trong bảng Users (#4). Mật khẩu không nằm ở đây, chỉ UserStore đụng tới.
public sealed class User
{
    public const string FreePlan = "Free Plan";
    public const string ProPlan = "Pro Plan";
    public const string Admin = "Admin";

    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Role { get; set; } = FreePlan;
    public int Rating { get; set; }            // điểm trình độ (#46, tùy chọn); 0 = chưa có
    public DateTime CreatedAt { get; set; }

    internal bool MustChangePassword { get; set; }

    public bool IsAdmin => Role == Admin;
}
