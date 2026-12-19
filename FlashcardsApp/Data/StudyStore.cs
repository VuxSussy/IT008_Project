using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Ghi kết quả học vào bảng CardProgress của người đang đăng nhập, lấy sổ lỗi. Xem docs/03-database.md,
// mục "Học xong một thẻ thì ghi gì".
public static class StudyStore
{
    // Ghi kết quả học một thẻ. rating: 1 Quên, 2 Khó, 3 Nhớ, 4 Dễ.
    // typedAnswer là chữ gõ sai; null nếu không gõ hoặc gõ đúng.
    // Ai gọi: StudyScreen.Rate, TypeAnswerScreen, ChallengeScreen.
    public static void SaveResult(int cardId, int rating, string? typedAnswer)
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction();
        SaveResult(conn, transaction, cardId, rating, typedAnswer);
        ActivityStore.MarkToday(conn, transaction, DateTime.Today);
        transaction.Commit();
    }

    internal static void SaveResult(SqlConnection conn, SqlTransaction transaction, int cardId, int rating, string? typedAnswer)
    {
        int wrongDelta = (rating == 1 || rating == 2) ? 1 : 0;

        using var cmd = new SqlCommand("""
            IF EXISTS (
                SELECT 1 FROM CardProgress WITH (UPDLOCK, HOLDLOCK)
                WHERE UserId = @userId AND CardId = @cardId
            )
                UPDATE CardProgress
                SET LastRating = @rating,
                    WrongCount = WrongCount + @wrongDelta,
                    LastWrongAnswer = CASE WHEN @rating IN (3, 4) THEN N'' ELSE ISNULL(@typedAnswer, LastWrongAnswer) END
                WHERE UserId = @userId AND CardId = @cardId;
            ELSE
                INSERT INTO CardProgress (UserId, CardId, LastRating, WrongCount, LastWrongAnswer)
                VALUES (@userId, @cardId, @rating, @wrongDelta, ISNULL(@typedAnswer, N''));
            """, conn, transaction);

        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
        cmd.Parameters.AddWithValue("@cardId", cardId);
        cmd.Parameters.AddWithValue("@rating", rating);
        cmd.Parameters.AddWithValue("@wrongDelta", wrongDelta);
        cmd.Parameters.AddWithValue("@typedAnswer", (object?)typedAnswer ?? DBNull.Value);

        cmd.ExecuteNonQuery();
    }

    // Các từ có LastRating là 1 hoặc 2 của người đang đăng nhập, từ sai nhiều lần đứng đầu.
    // Ai gọi: MistakeScreen, MainWindow (số trên nút Sổ lỗi), OverviewScreen (dòng Sổ lỗi).
    public static List<Flashcard> GetMistakes() 
    {
        // TODO (#12): giống FlashcardStore.GetAll, thêm WHERE LastRating IN (1, 2) ORDER BY WrongCount DESC
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT f.Id, f.FolderId, f.Word, f.Meaning,
                   f.Pronunciation, f.Example, f.ExampleTranslation, f.MemoryNote,
                   ISNULL(p.LastRating, 0), ISNULL(p.WrongCount, 0), ISNULL(p.LastWrongAnswer, '')
            FROM Flashcards f
            JOIN Folders fo ON fo.Id = f.FolderId
            LEFT JOIN CardProgress p ON p.CardId = f.Id AND p.UserId = @userId

            WHERE (fo.OwnerId = @userId
                    OR fo.CourseId IS NOT NULL
                    OR CAST(GETDATE() AS DATE) BETWEEN fo.StartDate AND fo.EndDate
                    OR EXISTS (SELECT 1 FROM ChallengeAnswers a
                               WHERE a.UserId = @userId AND a.CardId = f.Id AND a.IsCorrect = 0))
               AND p.LastRating IN (1, 2)
            ORDER BY p.WrongCount DESC
            """, conn);
        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);

        return FlashcardStore.Read(cmd);
    }
}
