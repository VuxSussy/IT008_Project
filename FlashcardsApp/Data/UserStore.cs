using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Đọc, ghi bảng Users: đăng nhập, đăng ký, xem và đặt lại mật khẩu cho User, điểm trình độ.
// Mọi câu SQL về tài khoản nằm ở đây. Xem docs/03-database.md.
// Các chỗ ghi "TODO (#số)" là phần còn phải viết. Trong Visual Studio mở View → Task List để thấy hết.
public static class UserStore
{
    // Đúng tên và mật khẩu thì gán Session.CurrentUser rồi trả về User; sai thì trả về null.
    // Ai gọi: LoginDialog, nút Đăng nhập.
    public static User? Login(string username, string password)
    {
        // TODO (#36): SELECT Id, Username, Role, Rating, CreatedAt FROM Users
        //     WHERE Username = @username AND PasswordHash = @hash
        // với @hash = HashPassword(username, password). Có dòng thì tạo User, gán Session.CurrentUser = user, trả về user.
        User? user = null;
        using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
        {
            conn.Open();
            string sql = @"SELECT Id, Username, Role, Rating, CreatedAt, PasswordResetExpiresAt FROM Users
                        WHERE Username = @username AND PasswordHash = @hash
                          AND (PasswordResetExpiresAt IS NULL OR PasswordResetExpiresAt > SYSUTCDATETIME())";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@hash", HashPassword(username, password));
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new User();
                        user.Id = int.Parse(reader["Id"].ToString());
                        user.Username = reader["Username"].ToString();
                        user.Role = reader["Role"].ToString();
                        user.Rating = int.Parse(reader["Rating"].ToString());
                        user.CreatedAt = reader.GetDateTime(4);
                        user.MustChangePassword = !reader.IsDBNull(5);
                    }
                }
            }

        }
        if (user != null)
        {
            Session.CurrentUser = user;
            return user;
        }
        return null;
    }

    // true nếu đã có tài khoản tên này. SQL Server so chữ không phân biệt hoa thường, nên "Lan" trùng "lan".
    // Ai gọi: LoginDialog khi đăng ký.
    public static bool UsernameExists(string username)
    {
        // TODO (#36): SELECT COUNT(*) FROM Users WHERE Username = @username, lớn hơn 0 thì trả về true
        using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
        {
            conn.Open();
            string sql = @"SELECT COUNT(*) FROM Users WHERE Username = @username";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read() && reader.GetInt32(0) > 0)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    // Tạo tài khoản Free Plan và một thư mục "Chưa phân loại" (IsDefault = 1) cho người đó.
    // Ai gọi: LoginDialog, nút Đăng ký (sau khi đã kiểm tra ô nhập).
    public static void Register(string username, string password)
    {
        // TODO (#36): INSERT INTO Users (Username, PasswordHash, Role) VALUES (@username, @hash, 'Free Plan');
        // lấy Id vừa tạo bằng SCOPE_IDENTITY(), rồi INSERT INTO Folders (Name, OwnerId, IsDefault) VALUES (N'Chưa phân loại', @id, 1)
        using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
        {
            conn.Open();
            string sql = @"INSERT INTO Users (Username, PasswordHash, Role)
                        VALUES (@username, @hash, 'Free Plan');
                        DECLARE @id INT = SCOPE_IDENTITY();
                        INSERT INTO Folders (Name, OwnerId, IsDefault)
                        VALUES (N'Chưa phân loại', @id, 1);";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@hash", HashPassword(username, password));

                cmd.ExecuteNonQuery();
            }        
        }
    }

    // Mọi tài khoản Free Plan và Pro Plan kèm số liệu học, cho tab Quản trị · Người dùng.
    public static List<UserSummary> GetAllUsers()
    {
        var users = new List<UserSummary>();

        // TODO (#44): đọc các dòng Role IN ('Free Plan', 'Pro Plan'), kèm số từ đã nhớ (CardProgress, LastRating >= 3),
        // chuỗi ngày (ActivityStore.GetStreakRanking), kỷ lục đua từ (MAX của RushResults) và điểm thử thách hôm nay
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT u.Id, u.Username, u.CreatedAt,
                COUNT(  DISTINCT CASE WHEN cp.LastRating >= 3 THEN cp.CardId END),
                ISNULL( MAX( r.Score ), 0),
                cr.Score,
                cr.Total,
                u.Role
            FROM Users u 
                LEFT JOIN CardProgress cp ON u.Id = cp.UserId
                LEFT JOIN RushResults r ON u.Id = r.UserId
                LEFT JOIN ChallengeResults cr ON cr.UserId = u.Id AND cr.Day = CAST(GETDATE() AS date)
            WHERE u.Role IN ('Free Plan', 'Pro Plan')
            GROUP BY u.Id, u.Username, u.CreatedAt, cr.Score, cr.Total, u.Role
            ORDER BY u.Id
            """, conn);

        conn.Open();
        using var reader = cmd.ExecuteReader();

        List<RankRow> rows = ActivityStore.GetStreakRanking();

        while (reader.Read())
        {
            users.Add(new UserSummary
            {
                UserId = reader.GetInt32(0),
                Username = reader.GetString(1),
                CreatedAt = reader.GetDateTime(2),
                Role = reader.GetString(7),
                LearnedCount = reader.GetInt32(3),
                BestRush = reader.GetInt32(4),
                TodayScore = reader.IsDBNull(5) ? "-"
                : reader.GetInt32(5).ToString() + "/" + reader.GetInt32(6).ToString(),
            });
        }
        foreach (var row in rows)
        {
            foreach (var user in users)
            {
                if (row.Username == user.Username)
                {
                    user.Streak = row.Score;
                }
            }
        }
        return users;
    }

    internal static bool ChangePassword(User user, string currentPassword, string newPassword)
    {
        if (Session.CurrentUser?.Id != user.Id) throw new UnauthorizedAccessException();
        if (string.Equals(currentPassword, newPassword, StringComparison.Ordinal)) return false;

        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            UPDATE dbo.Users SET PasswordHash = @newHash, PasswordResetExpiresAt = NULL
            WHERE Id = @id AND PasswordHash = @currentHash
              AND (PasswordResetExpiresAt IS NULL OR PasswordResetExpiresAt > SYSUTCDATETIME());
            """, conn);
        cmd.Parameters.AddWithValue("@id", user.Id);
        cmd.Parameters.Add("@currentHash", System.Data.SqlDbType.VarChar, 64).Value = HashPassword(user.Username, currentPassword);
        cmd.Parameters.Add("@newHash", System.Data.SqlDbType.VarChar, 64).Value = HashPassword(user.Username, newPassword);
        conn.Open();
        bool changed = cmd.ExecuteNonQuery() == 1;
        if (changed) user.MustChangePassword = false;
        return changed;
    }

    internal static bool ChangePlan(int userId, string currentPlan, string newPlan)
    {
        if (Session.CurrentUser?.IsAdmin != true) throw new UnauthorizedAccessException();
        if (newPlan is not (User.FreePlan or User.ProPlan)) throw new ArgumentOutOfRangeException(nameof(newPlan));

        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            UPDATE dbo.Users SET Role = @plan
            WHERE Id = @id AND Role = @currentPlan AND Role IN ('Free Plan', 'Pro Plan');
            """, conn);
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.Parameters.Add("@currentPlan", System.Data.SqlDbType.VarChar, 10).Value = currentPlan;
        cmd.Parameters.Add("@plan", System.Data.SqlDbType.VarChar, 10).Value = newPlan;
        conn.Open();
        return cmd.ExecuteNonQuery() == 1;
    }

    internal static string? CreateTemporaryPassword(int userId)
    {
        if (Session.CurrentUser is not { IsAdmin: true } admin) throw new UnauthorizedAccessException();

        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction();
        using var read = new SqlCommand("""
            SELECT Username FROM dbo.Users WITH (UPDLOCK)
            WHERE Id = @id AND Role IN ('Free Plan', 'Pro Plan');
            """, conn, transaction);
        read.Parameters.AddWithValue("@id", userId);
        if (read.ExecuteScalar() is not string username) return null;

        string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        using var update = new SqlCommand("""
            UPDATE target SET PasswordHash = @hash, PasswordResetExpiresAt = DATEADD(MINUTE, 30, SYSUTCDATETIME())
            FROM dbo.Users AS target
            WHERE target.Id = @id AND target.Role IN ('Free Plan', 'Pro Plan')
              AND EXISTS (SELECT 1 FROM dbo.Users WHERE Id = @admin AND Role = 'Admin');
            """, conn, transaction);
        update.Parameters.AddWithValue("@id", userId);
        update.Parameters.AddWithValue("@admin", admin.Id);
        update.Parameters.Add("@hash", System.Data.SqlDbType.VarChar, 64).Value = HashPassword(username, password);
        if (update.ExecuteNonQuery() != 1) return null;

        transaction.Commit();
        return password;
    }

    // Cộng, trừ điểm trình độ sau mỗi từ trong Thử thách hằng ngày. Tùy chọn.
    public static void UpdateRating(string word, bool correct)
    {
        // TODO (#46): chỉ làm khi Session.CurrentUser là User. Công thức ở #46:
        //     độ khó = Math.Min(800 + 40 * word.Length, 1600)
        //     khả năng đúng = 1 / (1 + 10^((độ khó - điểm) / 400))
        //     điểm mới = điểm + 16 * (kết quả - khả năng đúng), làm tròn
        // rồi UPDATE Users SET Rating = @rating và gán lại Session.CurrentUser.Rating
        if (Session.CurrentUser!.IsAdmin)
            return;

        int difficult = Math.Min(800 + 40 * word.Length, 1600);
        double challenge = 1 / (1 + 10 ^ ((difficult - Session.CurrentUser.Rating) / 400));
        int newRate =(int)Math.Round((Session.CurrentUser.Rating + 16.0 * ((correct ? 1 : 0) - challenge)));

        Session.CurrentUser.Rating = newRate;
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            UPDATE Users SET Rating = @rating
            WHERE Id = @id
            """, conn);

        cmd.Parameters.AddWithValue("@rating", newRate);
        cmd.Parameters.AddWithValue("@id", Session.CurrentUser!.Id);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    // Mã hóa mật khẩu: SHA-256 của "tên viết thường:mật khẩu", ra chuỗi chữ hoa và số.
    // Phải khớp với HASHBYTES('SHA2_256', 'lan:123456') trong dữ liệu mẫu của #4.
    private static string HashPassword(string username, string password)
    {
        // TODO (#36): thêm "using System.Security.Cryptography;" và "using System.Text;" ở đầu file, rồi
        //     var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(username.ToLower() + ":" + password));
        //     return Convert.ToHexString(bytes);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(username.ToLower() + ":" + password));
        return Convert.ToHexString(bytes);
    }
}
