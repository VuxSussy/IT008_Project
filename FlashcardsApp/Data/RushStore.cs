using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public static class RushStore
{
    public static void Save(int score)
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction();
        using var cmd = new SqlCommand("INSERT INTO RushResults (UserId, Score) VALUES (@userId, @score)", conn, transaction);
        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
        cmd.Parameters.AddWithValue("@score", score);
        cmd.ExecuteNonQuery();
        ActivityStore.MarkToday(conn, transaction, DateTime.Today);
        transaction.Commit();
    }

    public static int GetBest()
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("SELECT ISNULL(MAX(Score), 0) FROM RushResults WHERE UserId = @userId", conn);
        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public static List<RankRow> GetRanking()
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT u.Id, u.Username, MAX(r.Score), RANK() OVER (ORDER BY MAX(r.Score) DESC)
            FROM Users u JOIN RushResults r ON r.UserId = u.Id
            WHERE u.Role IN ('Free Plan', 'Pro Plan')
            GROUP BY u.Id, u.Username
            ORDER BY MAX(r.Score) DESC, u.Username
            """, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        var rows = new List<RankRow>();
        while (reader.Read())
            rows.Add(new RankRow
            {
                IsMe = reader.GetInt32(0) == Session.CurrentUser!.Id,
                Username = reader.GetString(1),
                Score = reader.GetInt32(2),
                Rank = (int)reader.GetInt64(3)
            });
        return rows;
    }
}
