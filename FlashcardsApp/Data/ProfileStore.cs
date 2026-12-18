using System.Data;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Số liệu cho màn Hồ sơ của người đang đăng nhập. Lớp này chỉ đọc, không ghi gì.
public static class ProfileStore
{
    // Mọi ngày có học. Ai gọi: ProfileScreen (lịch ngày học).
    public static HashSet<DateTime> GetStudyDays()
    {
        return Read("SELECT Day FROM StudyDays WHERE UserId = @userId", reader => reader.GetDateTime(0)).ToHashSet();
    }

    // Các lượt thử thách, mới nhất đứng đầu. Ai gọi: ProfileScreen (ô Thử thách và tab Lịch sử).
    public static List<ChallengeResult> GetChallengeHistory()
    {
        return Read("""
            SELECT Day, Score, Total, Seconds FROM ChallengeResults
            WHERE UserId = @userId ORDER BY Day DESC
            """, ReadChallenge);
    }

    // Điểm các lượt Đua từ, cũ nhất đứng đầu. Ai gọi: ProfileScreen (ô Đua từ).
    public static List<int> GetRushScores()
    {
        return Read("SELECT Score FROM RushResults WHERE UserId = @userId ORDER BY PlayedAt, Id", reader => reader.GetInt32(0));
    }

    private static ChallengeResult ReadChallenge(SqlDataReader reader) => new()
    {
        Date = reader.GetDateTime(0),
        Score = reader.GetInt32(1),
        Total = reader.GetInt32(2),
        Seconds = reader.GetInt32(3)
    };

    private static List<T> Read<T>(string sql, Func<SqlDataReader, T> readRow)
    {
        var rows = new List<T>();
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@userId", SqlDbType.Int).Value = Session.CurrentUser!.Id;
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            rows.Add(readRow(reader));
        return rows;
    }
}
