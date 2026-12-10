using System.Data;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Đọc, ghi bảng Users: đăng nhập, đăng ký, xem và đặt lại mật khẩu cho User, điểm trình độ.
// Mọi câu SQL về tài khoản nằm ở đây. Xem docs/03-database.md.
// Các chỗ ghi "TODO (#số)" là phần còn phải viết. Trong Visual Studio mở View → Task List để thấy hết.
public static class UserStore
{
    // Tìm không phân biệt hoa thường. Ưu tiên tên đúng từng ký tự nếu DB cũ có tên chỉ khác hoa/thường.
    public static User? Login(string username, string password)
    {
        username = username.Trim();
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT TOP (2) Id, Username, Role, Rating, CreatedAt, PasswordHash
            FROM dbo.Users
            WHERE Username COLLATE Latin1_General_100_CI_AS = @username
            ORDER BY CASE WHEN Username COLLATE Latin1_General_100_BIN2 = @username THEN 0 ELSE 1 END, Id
            """, conn);
        cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
        conn.Open();

        User user;
        string stored;
        using (var reader = cmd.ExecuteReader())
        {
            if (!reader.Read()) return null;
            user = ReadUser(reader);
            stored = reader.GetString(5);

            if (!string.Equals(username, user.Username, StringComparison.Ordinal) && reader.Read())
                return null;
        }

        if (!PasswordHash.Verify(stored, user.Username, password)) return null;

        // Chỉ nâng cấp nếu mật khẩu chưa bị đổi trong lúc xác thực.
        if (PasswordHash.IsLegacy(stored) && !UpdatePassword(conn, user.Id, PasswordHash.Create(password), stored))
        {
            using var read = new SqlCommand("SELECT PasswordHash FROM dbo.Users WHERE Id = @id;", conn);
            read.Parameters.Add("@id", SqlDbType.Int).Value = user.Id;
            if (read.ExecuteScalar() is not string current || !PasswordHash.Verify(current, user.Username, password))
                return null;
        }

        return user;
    }

    // Trả về tài khoản mới khi tài khoản và thư mục mặc định đã được ghi, hoặc null nếu tên trùng.
    public static User? Register(string username, string password)
    {
        username = username.Trim();
        if (AccountValidation.UsernameError(username) is { } usernameError)
            throw new ArgumentException(usernameError, nameof(username));
        if (AccountValidation.PasswordError(password) is { } passwordError)
            throw new ArgumentException(passwordError, nameof(password));

        string hash = PasswordHash.Create(password);
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction(IsolationLevel.Serializable);

        using var cmd = new SqlCommand("""
            IF NOT EXISTS (
                SELECT 1 FROM dbo.Users WITH (UPDLOCK, HOLDLOCK)
                WHERE Username COLLATE Latin1_General_100_CI_AS = @username
            )
                INSERT INTO dbo.Users (Username, PasswordHash, Role)
                OUTPUT INSERTED.Id, INSERTED.Username, INSERTED.Role, INSERTED.Rating, INSERTED.CreatedAt
                VALUES (@username, @hash, 'User');
            """, conn, transaction);
        cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
        cmd.Parameters.Add("@hash", SqlDbType.VarChar, PasswordHash.ColumnSize).Value = hash;

        User user;
        try
        {
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;
            user = ReadUser(reader);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return null;
        }

        using var createFolder = new SqlCommand("""
            INSERT INTO dbo.Folders (Name, OwnerId, IsDefault)
            VALUES (N'Chưa phân loại', @id, 1);
            """, conn, transaction);
        createFolder.Parameters.Add("@id", SqlDbType.Int).Value = user.Id;
        createFolder.ExecuteNonQuery();
        transaction.Commit();
        return user;
    }

    private static User ReadUser(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Username = reader.GetString(1),
        Role = reader.GetString(2),
        Rating = reader.GetInt32(3),
        CreatedAt = reader.GetDateTime(4)
    };

    // Mọi tài khoản User kèm số liệu học, cho tab Quản trị · Người dùng.
    public static List<UserSummary> GetAllUsers()
    {
        var users = new List<UserSummary>();

        // TODO (#44): đọc các dòng Role = 'User', kèm số từ đã nhớ (CardProgress, LastRating >= 3),
        // chuỗi ngày (ActivityStore.GetStreakRanking), kỷ lục đua từ (MAX của RushResults) và điểm thử thách hôm nay
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT u.Id, u.Username, u.CreatedAt,
                COUNT(  DISTINCT CASE WHEN cp.LastRating >= 3 THEN cp.CardId END),
                ISNULL( MAX( r.Score ), 0),
                cr.Score,
                cr.Total
            FROM Users u 
                LEFT JOIN CardProgress cp ON u.Id = cp.UserId
                LEFT JOIN RushResults r ON u.Id = r.UserId
                LEFT JOIN ChallengeResults cr ON cr.UserId = u.Id AND cr.Day = CAST(GETDATE() AS date)
            WHERE u.Role = 'User'
            GROUP BY u.Id, u.Username, u.CreatedAt, cr.Score, cr.Total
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

    // Ai gọi: AdminUserPanel. Chỉ đặt lại mật khẩu cho tài khoản User.
    public static bool ResetPassword(int userId)
    {
        if (Session.CurrentUser?.IsAdmin != true) throw new UnauthorizedAccessException();

        string hash = PasswordHash.Create("123456");
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            UPDATE dbo.Users SET PasswordHash = @hash WHERE Id = @id AND Role = 'User';
            """, conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
        cmd.Parameters.Add("@hash", SqlDbType.VarChar, PasswordHash.ColumnSize).Value = hash;
        conn.Open();
        return cmd.ExecuteNonQuery() == 1;
    }

    public static bool ChangePassword(User user, string currentPassword, string newPassword)
    {
        if (Session.CurrentUser?.Id != user.Id) throw new UnauthorizedAccessException();
        if (AccountValidation.PasswordError(newPassword) is { } error)
            throw new ArgumentException(error, nameof(newPassword));

        using var conn = new SqlConnection(Database.ConnectionString);
        using var read = new SqlCommand("SELECT PasswordHash FROM dbo.Users WHERE Id = @id;", conn);
        read.Parameters.Add("@id", SqlDbType.Int).Value = user.Id;
        conn.Open();

        if (read.ExecuteScalar() is not string stored || !PasswordHash.Verify(stored, user.Username, currentPassword))
            return false;

        return UpdatePassword(conn, user.Id, PasswordHash.Create(newPassword), stored);
    }

    private static bool UpdatePassword(SqlConnection conn, int userId, string hash, string previousHash)
    {
        using var cmd = new SqlCommand("""
            UPDATE dbo.Users SET PasswordHash = @hash
            WHERE Id = @id AND PasswordHash COLLATE Latin1_General_100_BIN2 = @previousHash;
            """, conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
        cmd.Parameters.Add("@hash", SqlDbType.VarChar, PasswordHash.ColumnSize).Value = hash;
        cmd.Parameters.Add("@previousHash", SqlDbType.VarChar, PasswordHash.ColumnSize).Value = previousHash;
        return cmd.ExecuteNonQuery() == 1;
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

}
