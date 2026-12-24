using System.Data;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public static class ChallengeStore
{
    internal const int MinimumWordCount = 5;

    public static List<Flashcard> GetTodayCards() => GetCards(DateTime.Today);

    internal static List<Flashcard> GetCards(DateTime date)
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            DECLARE @folderId INT = (
                SELECT d.FolderId FROM DailyChallenges d
                JOIN Folders fo ON fo.Id = d.FolderId
                JOIN Users u ON u.Id = fo.OwnerId AND u.Role = 'Admin'
                WHERE d.Day = @day
            );
            SELECT f.Id, f.FolderId, f.Word, f.Meaning, f.Pronunciation, f.Example,
                   f.ExampleTranslation, f.MemoryNote, 0, 0, N''
            FROM Flashcards f JOIN Folders fo ON fo.Id = f.FolderId
            WHERE fo.Id = @folderId
               OR (@folderId IS NULL AND (fo.CourseId IS NOT NULL
                   OR @day BETWEEN fo.StartDate AND fo.EndDate))
            ORDER BY f.Id
            """, conn);
        cmd.Parameters.Add("@day", SqlDbType.Date).Value = date.Date;
        return SelectCards(FlashcardStore.Read(cmd), date);
    }

    internal static List<Flashcard> SelectCards(IEnumerable<Flashcard> cards, DateTime date)
    {
        var ordered = cards.OrderBy(card => card.Id).ToArray();
        if (ordered.Length < MinimumWordCount) return [];
        var random = new Random(date.Year * 10000 + date.Month * 100 + date.Day);
        random.Shuffle(ordered);
        return ordered.Take(10).ToList();
    }

    public static ChallengeResult? GetMyResult(DateTime date)
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = AttemptCommand(conn, date, """
            SELECT Score, Total, Seconds FROM ChallengeResults WHERE UserId = @userId AND Day = @day
            """);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? new ChallengeResult
        {
            Date = date.Date, Score = reader.GetInt32(0), Total = reader.GetInt32(1), Seconds = reader.GetInt32(2)
        } : null;
    }

    public static void Begin(int total)
    {
        var date = DateTime.Today;
        var cards = GetCards(date);
        if (cards.Count == total && total >= 5) Begin(date, cards);
    }

    // Chỉ lượt đầu tiên tạo được kết quả; giữ cả từ chưa trả lời để xem lại sau.
    internal static bool Begin(DateTime date, IReadOnlyList<Flashcard> cards)
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction();
        using var cmd = AttemptCommand(conn, date, """
            INSERT INTO ChallengeResults (UserId, Day, Score, Total, Seconds)
            SELECT @userId, @day, 0, @total, 0
            WHERE NOT EXISTS (SELECT 1 FROM ChallengeResults WITH (UPDLOCK, HOLDLOCK)
                              WHERE UserId = @userId AND Day = @day);
            """, transaction);
        cmd.Parameters.AddWithValue("@total", cards.Count);
        if (cmd.ExecuteNonQuery() == 0) return false;

        using var insert = AttemptCommand(conn, date, """
            INSERT INTO ChallengeAnswers (UserId, Day, Position, CardId, Word)
            VALUES (@userId, @day, @position, @cardId, @word)
            """, transaction);
        var position = insert.Parameters.Add("@position", SqlDbType.Int);
        var cardId = insert.Parameters.Add("@cardId", SqlDbType.Int);
        var word = insert.Parameters.Add("@word", SqlDbType.NVarChar, 100);
        for (int i = 0; i < cards.Count; i++)
        {
            position.Value = i;
            cardId.Value = cards[i].Id;
            word.Value = cards[i].Word;
            insert.ExecuteNonQuery();
        }
        transaction.Commit();
        return true;
    }

    public static void UpdateScore(int score, int seconds)
    {
        var date = DateTime.Today;
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction();
        UpdateScore(conn, transaction, date, score, seconds);
        transaction.Commit();
    }

    private static void UpdateScore(SqlConnection conn, SqlTransaction transaction, DateTime date, int score, int seconds)
    {
        using var cmd = AttemptCommand(conn, date, """
            UPDATE ChallengeResults SET Score = @score, Seconds = @seconds
            WHERE UserId = @userId AND Day = @day
            """, transaction);
        cmd.Parameters.AddWithValue("@score", score);
        cmd.Parameters.AddWithValue("@seconds", seconds);
        if (cmd.ExecuteNonQuery() == 1) ActivityStore.MarkToday(conn, transaction, date);
    }

    internal static bool RecordAnswer(DateTime date, int position, int score, int seconds, bool correct, string typed)
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction();
        using var cmd = AttemptCommand(conn, date, """
            UPDATE ChallengeAnswers SET IsCorrect = @correct
            OUTPUT inserted.CardId
            WHERE UserId = @userId AND Day = @day AND Position = @position AND IsCorrect IS NULL
            """, transaction);
        cmd.Parameters.AddWithValue("@position", position);
        cmd.Parameters.AddWithValue("@correct", correct);
        if (cmd.ExecuteScalar() is not int cardId) return false;

        if (!correct)
            StudyStore.SaveResult(conn, transaction, cardId, 1, typed);

        UpdateScore(conn, transaction, date, score, seconds);
        transaction.Commit();
        return true;
    }

    internal static List<(string Word, bool? Correct)> GetAnswers(DateTime date)
    {
        var answers = new List<(string, bool?)>();
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = AttemptCommand(conn, date, """
            SELECT Word, IsCorrect FROM ChallengeAnswers
            WHERE UserId = @userId AND Day = @day ORDER BY Position
            """);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            answers.Add((reader.GetString(0), reader.IsDBNull(1) ? (bool?)null : reader.GetBoolean(1)));
        return answers;
    }

    public static List<RankRow> GetRanking(DateTime date) => ReadRanking(date.Date, date.Date);
    public static List<RankRow> GetWeekRanking()
    {
        var today = DateTime.Today;
        return ReadRanking(today.AddDays(-6), today);
    }

    private static List<RankRow> ReadRanking(DateTime from, DateTime to)
    {
        var rows = new List<RankRow>();
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT u.Id, u.Username, SUM(r.Score), SUM(r.Seconds),
                   CAST(RANK() OVER (ORDER BY SUM(r.Score) DESC, SUM(r.Seconds)) AS INT)
            FROM ChallengeResults r JOIN Users u ON u.Id = r.UserId
            WHERE u.Role IN ('Free Plan', 'Pro Plan') AND r.Day BETWEEN @from AND @to
            GROUP BY u.Id, u.Username
            ORDER BY SUM(r.Score) DESC, SUM(r.Seconds), u.Username
            """, conn);
        cmd.Parameters.Add("@from", SqlDbType.Date).Value = from;
        cmd.Parameters.Add("@to", SqlDbType.Date).Value = to;
        conn.Open();
        using var reader = cmd.ExecuteReader();
        int? currentId = Session.CurrentUser?.Id;
        while (reader.Read())
            rows.Add(new RankRow
            {
                IsMe = reader.GetInt32(0) == currentId, Username = reader.GetString(1),
                Score = reader.GetInt32(2), Detail = FormatTime(reader.GetInt32(3)), Rank = reader.GetInt32(4)
            });
        return rows;
    }

    internal static string FormatTime(int seconds) => $"{seconds / 60}:{seconds % 60:00}";

    private static SqlCommand AttemptCommand(SqlConnection conn, DateTime date, string sql, SqlTransaction? transaction = null)
    {
        var cmd = new SqlCommand(sql, conn, transaction);
        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
        cmd.Parameters.Add("@day", SqlDbType.Date).Value = date.Date;
        return cmd;
    }

    // ===== Admin soạn lịch (#42) =====

    // Lịch của days ngày tính từ from. Ngày không có dòng trong DailyChallenges là Tự chọn.
    public static List<ChallengeDay> GetSchedule(DateTime from, int days)
    {
        var schedule = Enumerable.Range(0, days)
            .Select(i => new ChallengeDay { Date = from.Date.AddDays(i) }).ToList();
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT d.Day, f.Id, f.Name FROM DailyChallenges d
            JOIN Folders f ON f.Id = d.FolderId
            WHERE d.Day >= @start AND d.Day < @end
            """, conn);
        cmd.Parameters.Add("@start", SqlDbType.Date).Value = from.Date;
        cmd.Parameters.Add("@end", SqlDbType.Date).Value = from.Date.AddDays(days);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var day = schedule[(reader.GetDateTime(0) - from.Date).Days];
            day.FolderId = reader.GetInt32(1);
            day.FolderName = reader.GetString(2);
        }
        return schedule;
    }

    public static void SetFolder(DateTime date, int? folderId) =>
        SaveSchedule([new ChallengeDay { Date = date, FolderId = folderId }]);

    // Lưu cả lịch trong một giao dịch để tránh chỉ cập nhật một phần.
    public static void SaveSchedule(IEnumerable<ChallengeDay> schedule)
    {
        if (Session.CurrentUser?.IsAdmin != true) throw new UnauthorizedAccessException();
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction();
        using var cmd = new SqlCommand("""
            IF @folder IS NULL
                DELETE FROM DailyChallenges WHERE Day = @day;
            ELSE IF NOT EXISTS (SELECT 1 FROM Folders WHERE Id = @folder AND OwnerId = @admin)
                THROW 50001, N'Thư mục không còn khả dụng.', 1;
            ELSE
            BEGIN
                UPDATE DailyChallenges WITH (UPDLOCK, HOLDLOCK) SET FolderId = @folder WHERE Day = @day;
                IF @@ROWCOUNT = 0 INSERT INTO DailyChallenges (Day, FolderId) VALUES (@day, @folder);
            END
            """, conn, transaction);
        cmd.Parameters.AddWithValue("@admin", Session.CurrentUser.Id);
        var date = cmd.Parameters.Add("@day", SqlDbType.Date);
        var folder = cmd.Parameters.Add("@folder", SqlDbType.Int);
        foreach (var day in schedule)
        {
            date.Value = day.Date.Date;
            folder.Value = (object?)day.FolderId ?? DBNull.Value;
            cmd.ExecuteNonQuery();
        }
        transaction.Commit();
    }
}
