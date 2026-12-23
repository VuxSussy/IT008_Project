using System.Data;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Ngày nào người dùng có học (bảng StudyDays) và chuỗi ngày học liên tiếp, giống streak của chess.com.
public static class ActivityStore
{
    // Thêm một dòng StudyDays cho hôm nay nếu chưa có.
    // Ai gọi: StudyStore.SaveResult, ChallengeStore.UpdateScore, RushStore.Save.
    public static void MarkToday()
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        MarkToday(conn, null, DateTime.Today);
    }

    internal static void MarkToday(SqlConnection conn, SqlTransaction? transaction, DateTime date)
    {
        using var cmd = new SqlCommand("""
            INSERT INTO StudyDays (UserId, Day)
            SELECT @userId, @day
            WHERE NOT EXISTS (SELECT 1 FROM StudyDays WITH (UPDLOCK, HOLDLOCK)
                              WHERE UserId = @userId AND Day = @day)
            """, conn, transaction);
        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
        cmd.Parameters.Add("@day", SqlDbType.Date).Value = date.Date;
        cmd.ExecuteNonQuery();
    }

    // Trả về List các ngày học
    private static List<DateTime> GetStudyDays(int ID)
    {
        var days = new List<DateTime>();

        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT Day FROM StudyDays
            WHERE UserId = @userId
            ORDER BY Day DESC
            """, conn);
        cmd.Parameters.AddWithValue("@userId", ID);

        conn.Open();
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            if (!reader.IsDBNull(0))
                days.Add(reader.GetDateTime(0));
        }

        return days;
    }


    // Tính Steak dựa vào List các ngày học
    private static int CalcCurrentStreak(List<DateTime> daysDesc)
    {
        var expected = DateTime.Today;
        if (daysDesc.Count > 0 && daysDesc[0] < expected)
            expected = expected.AddDays(-1);

        int streak = 0;
        foreach (var day in daysDesc)
        {
            if (day != expected) break;
            streak++;
            expected = expected.AddDays(-1);
        }
        return streak;
    }

    // Số ngày liên tiếp có học, tính lùi từ hôm nay. Hôm nay chưa học thì đếm từ hôm qua.
    // Ai gọi: OverviewScreen (streakLabel).
    public static int GetStreak()
    {
        // TODO (#38): đọc các ngày học của Session.CurrentUser, xếp mới nhất trước, đếm tới ngày đầu tiên bị hụt
        // (code mẫu ở docs/03)

        // days: SELECT Day FROM StudyDays WHERE UserId = @userId ORDER BY Day DESC

        return CalcCurrentStreak(GetStudyDays(Session.CurrentUser!.Id));
    }

    // Chuỗi dài nhất từng có. Ai gọi: OverviewScreen (ToolTip của streakLabel).
    public static int GetBestStreak()
    {
        // TODO (#38)
        var days = GetStudyDays(Session.CurrentUser!.Id);

        if (days.Count == 0)
            return 0;
        
        var expected = days[0];

        int BestStreak = 0;
        int streak = 0;

        foreach (var day in days)
        {
            if (day != expected)
            {
                expected = day;
                streak = 0;
            }
            streak++;
            if (streak > BestStreak) BestStreak = streak;
            expected = expected.AddDays(-1);
        }

        return BestStreak;
    }

    // Chuỗi hiện tại của mọi tài khoản User, từ cao xuống thấp.
    // Ai gọi: LeaderboardScreen (tab Chuỗi ngày), UserStore.GetAllUsers.
    public static List<RankRow> GetStreakRanking()
    {
        var rows = new List<RankRow>();
        var userList = new List<(int Id, string Username)>();

        // TODO (#38): mỗi User một RankRow; Score là chuỗi ngày, IsMe = (Id == Session.CurrentUser.Id)

        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT Id, Username
            FROM Users
            WHERE Role IN ('Free Plan', 'Pro Plan')
            """, conn);

        {
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                userList.Add((
                    reader.GetInt32(0),
                    reader.GetString(1)
                    ));
            }
        }

        int currentUserId = Session.CurrentUser!.Id;
        foreach (var user in userList)
        {
            rows.Add(new RankRow
            {
                Username = user.Username,
                Score = CalcCurrentStreak(GetStudyDays(user.Id)),
                IsMe = user.Id == currentUserId
            });

        }

        rows.Sort ((a, b) =>
        {
            int cmp = b.Score.CompareTo(a.Score);
            return cmp != 0 ? cmp : string.Compare(a.Username, b.Username, StringComparison.Ordinal);
        });

        int rank = 0, prevScore = -1;
        for (int i = 0; i < rows.Count; i++)
        {
            if (rows[i].Score != prevScore)
            {
                rank = i + 1;
                prevScore = rows[i].Score;
            }
            rows[i].Rank = rank;
        }

        return rows;
    }
}
