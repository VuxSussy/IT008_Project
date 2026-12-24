using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

public static class FlashcardStore
{
    // Câu SELECT chung: từ kèm mức nhớ của người đang đăng nhập (LEFT JOIN, chưa học thì 0, 0, "")
    private const string SelectSql = """
        SELECT f.Id, f.FolderId, f.Word, f.Meaning,
               f.Pronunciation, f.Example, f.ExampleTranslation, f.MemoryNote,
               ISNULL(p.LastRating, 0), ISNULL(p.WrongCount, 0), ISNULL(p.LastWrongAnswer, '')
        FROM Flashcards f
        JOIN Folders fo ON fo.Id = f.FolderId
        LEFT JOIN CardProgress p ON p.CardId = f.Id AND p.UserId = @userId

        """;

    // Lấy tất cả từ người đang đăng nhập được thấy, kèm mức nhớ của người đó.
    // Điều kiện WHERE giống hệt FolderStore.GetAll, sửa bên này thì sửa cả bên đó.
    // Ai gọi: màn Học, Tổng quan, Gõ đáp án, Ghép cặp.
    public static List<Flashcard> GetAll()
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        // TODO (#39): đổi "fo.CourseId IS NOT NULL" thành chỉ các bài đã mở (CourseStore.GetUnlockedFolderIds)
        using var cmd = new SqlCommand();
        cmd.Connection = conn;
        string unlockedClause = CourseStore.BuildUnlockedClause(cmd, "fo.Id");
        cmd.CommandText = SelectSql + $"""
            WHERE fo.OwnerId = @userId{unlockedClause}
               OR CAST(GETDATE() AS DATE) BETWEEN fo.StartDate AND fo.EndDate
            ORDER BY f.Id
            """;
        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
        return Read(cmd);
    }

    // Lấy các từ của một thư mục. Ai gọi: màn Thư mục, StudyScreen.StartFolder.
    public static List<Flashcard> GetByFolder(int folderId)
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand(SelectSql + "WHERE f.FolderId = @folderId ORDER BY f.Id", conn);
        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
        cmd.Parameters.AddWithValue("@folderId", folderId);
        return Read(cmd);
    }

    // Chạy câu SELECT (cột theo đúng thứ tự trong SelectSql) và đổi từng dòng thành Flashcard.
    // StudyStore.GetMistakes (#12) cũng dùng được hàm này.
    internal static List<Flashcard> Read(SqlCommand cmd)
    {
        var cards = new List<Flashcard>();
        cmd.Connection.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            cards.Add(new Flashcard
            {
                Id = reader.GetInt32(0),
                FolderId = reader.GetInt32(1),
                Word = reader.GetString(2),
                Meaning = reader.GetString(3),
                Pronunciation = reader.GetString(4),
                Example = reader.GetString(5),
                ExampleTranslation = reader.GetString(6),
                MemoryNote = reader.GetString(7),
                LastRating = reader.GetInt32(8),
                WrongCount = reader.GetInt32(9),
                LastWrongAnswer = reader.GetString(10)
            });
        }
        return cards;
    }


    // Thêm một từ. Ai gọi: AddCardDialog, ImportWordsDialog (qua màn Thư mục).
    public static void Add(Flashcard card)
    {
        // TODO (#7): code mẫu ở docs/02 mục 4, INSERT đủ các cột của docs/03
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            INSERT INTO Flashcards (FolderId, Word, Meaning, Pronunciation, Example, ExampleTranslation, MemoryNote)
            VALUES (@folderId, @word, @meaning, @pronunciation, @example, @exampleTranslation, @memoryNote)
            """
            , conn);
        cmd.Parameters.AddWithValue("@folderId", card.FolderId);
        cmd.Parameters.AddWithValue("@word", card.Word);
        cmd.Parameters.AddWithValue("@meaning", card.Meaning);
        cmd.Parameters.AddWithValue("@pronunciation", card.Pronunciation ?? string.Empty);
        cmd.Parameters.AddWithValue("@example", card.Example ?? string.Empty);
        cmd.Parameters.AddWithValue("@exampleTranslation", card.ExampleTranslation ?? string.Empty);
        cmd.Parameters.AddWithValue("@memoryNote", card.MemoryNote ?? string.Empty);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    // Sửa một từ, tìm theo card.Id. Ai gọi: màn Thư mục, nút sửa trong bảng từ.
    public static void Update(Flashcard card)
    {
        // TODO (#7)
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            UPDATE Flashcards
            SET FolderId = @folderId,
                Word = @word,
                Meaning = @meaning,
                Pronunciation = @pronunciation,
                Example = @example,
                ExampleTranslation = @exampleTranslation,
                MemoryNote = @memoryNote
            WHERE Id = @id
            """, conn);

        cmd.Parameters.AddWithValue("@id", card.Id);
        cmd.Parameters.AddWithValue("@folderId", card.FolderId);
        cmd.Parameters.AddWithValue("@word", card.Word);
        cmd.Parameters.AddWithValue("@meaning", card.Meaning);
        cmd.Parameters.AddWithValue("@pronunciation", card.Pronunciation ?? string.Empty);
        cmd.Parameters.AddWithValue("@example", card.Example ?? string.Empty);
        cmd.Parameters.AddWithValue("@exampleTranslation", card.ExampleTranslation ?? string.Empty);
        cmd.Parameters.AddWithValue("@memoryNote", card.MemoryNote ?? string.Empty);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    // Xóa một từ. Ai gọi: màn Thư mục, nút xóa trong bảng từ (sau khi hỏi lại).
    public static void Delete(int id)
    {
        // TODO (#7)
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            DELETE FROM Flashcards
            WHERE Id = @id
            """
            , conn);
        cmd.Parameters.AddWithValue("@id", id);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    internal static List<(string Word, string Meaning)> GetOwnedWordPairs()
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT f.Word, f.Meaning
            FROM Flashcards f JOIN Folders d ON d.Id = f.FolderId
            WHERE d.OwnerId = @userId
            """, conn);
        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        var pairs = new List<(string, string)>();
        while (reader.Read()) pairs.Add((reader.GetString(0), reader.GetString(1)));
        return pairs;
    }

    // true nếu thư mục của người đang đăng nhập đã có từ trùng cả từ lẫn nghĩa. SQL Server so không phân biệt hoa thường, nên so thẳng trong câu SQL.
    public static bool Exists(string word, string meaning)
    {
        // TODO (#7): SELECT COUNT(*) FROM Flashcards f JOIN Folders d ON d.Id = f.FolderId
        //     WHERE d.OwnerId = @userId AND f.Word = @word AND f.Meaning = @meaning
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT COUNT(*)
            FROM   Flashcards f
                   JOIN Folders d
                   ON  d.Id = f.FolderId
            WHERE  d.OwnerId = @userId
                   AND f.Word = @word
                   AND f.Meaning = @meaning
            """
            , conn);

        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
        cmd.Parameters.AddWithValue("@word", word.Trim());
        cmd.Parameters.AddWithValue("@meaning", meaning.Trim());

        conn.Open();
        int count = Convert.ToInt32(cmd.ExecuteScalar());
        return count > 0;
    }
}
