using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

// Đọc, ghi bảng Courses và các bài (thư mục có CourseId). Xem docs/03-database.md.
public static class CourseStore
{
    // Tất cả khóa học. Ai gọi: CourseScreen, AdminCoursePanel.
    public static List<Course> GetAll()
    {
        var courses = new List<Course>();

        // TODO (#39): SELECT Id, Title, Description FROM Courses ORDER BY Id
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("SELECT Id, Title, Description FROM Courses ORDER BY Id", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            courses.Add(new Course
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Description = reader.IsDBNull(2) ? "" : reader.GetString(2)
            });
        }

        return courses;
    }

    // Các bài của một khóa, theo thứ tự, kèm số từ đã nhớ của người đang đăng nhập.
    // Bài 1 luôn mở, bài sau mở khi bài trước IsDone. Admin thấy mọi bài đều mở.
    // Ai gọi: CourseScreen, OverviewScreen (dòng Học tiếp), AdminCoursePanel.
    public static List<Lesson> GetLessons(int courseId)
    {
        var lessons = new List<Lesson>();

        // TODO (#39): đọc Folders WHERE CourseId = @courseId ORDER BY LessonOrder, đếm từ và từ đã nhớ (code mẫu ở docs/03).
        // Đọc xong thì đi từ bài 1: IsUnlocked = (i == 0) || lessons[i - 1].IsDone || Session.CurrentUser.IsAdmin
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT d.Id, d.Name, d.LessonOrder,
                   COUNT(f.Id)                                   AS WordCount,
                   COUNT(CASE WHEN p.LastRating >= 3 THEN 1 END) AS LearnedCount
            FROM Folders d
            LEFT JOIN Flashcards f   ON f.FolderId = d.Id
            LEFT JOIN CardProgress p ON p.CardId = f.Id AND p.UserId = @userId
            WHERE d.CourseId = @courseId
            GROUP BY d.Id, d.Name, d.LessonOrder
            ORDER BY d.LessonOrder, d.Id
            """, conn);
        cmd.Parameters.AddWithValue("@userId", Session.CurrentUser?.Id ?? 0);
        cmd.Parameters.AddWithValue("@courseId", courseId);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lessons.Add(new Lesson
            {
                FolderId = reader.GetInt32(0),
                Name = reader.GetString(1),
                Order = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                WordCount = reader.GetInt32(3),
                LearnedCount = reader.GetInt32(4)
            });
        }

        bool isAdmin = Session.CurrentUser?.IsAdmin == true;
        bool unlocked = true;
        foreach (var lesson in lessons)
        {
            lesson.IsUnlocked = isAdmin || unlocked;
            // Bài rỗng không tính hoàn thành và cũng không chặn các bài sau.
            if (lesson.WordCount > 0) unlocked = unlocked && lesson.IsDone;
        }

        return lessons;
    }

    // Id các thư mục là bài đang mở với người đang đăng nhập.
    // Ai gọi: FlashcardStore.GetAll, FolderStore.GetAll (để bỏ các bài còn khóa).
    public static List<int> GetUnlockedFolderIds()
    {
        var folderIds = new List<int>();

        // TODO (#39): gọi GetAll(), với mỗi khóa gọi GetLessons, lấy FolderId của bài IsUnlocked
        foreach (var course in GetAll())
        {
            foreach (var lesson in GetLessons(course.Id))
            {
                if (lesson.IsUnlocked)
                {
                    folderIds.Add(lesson.FolderId);
                }
            }
        }

        return folderIds;
    }

    internal static string BuildUnlockedClause(SqlCommand cmd, string folderIdColumn)
    {
        var unlockedIds = GetUnlockedFolderIds();
        if (unlockedIds.Count == 0) return "";

        var paramNames = new string[unlockedIds.Count];
        for (int i = 0; i < unlockedIds.Count; i++)
        {
            string paramName = $"@unlocked{i}";
            paramNames[i] = paramName;
            cmd.Parameters.AddWithValue(paramName, unlockedIds[i]);
        }

        return $" OR {folderIdColumn} IN ({string.Join(", ", paramNames)})";
    }

    public static int Add(string title, string description)
    {
        RequireAdmin();
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            INSERT INTO Courses (Title, Description)
            OUTPUT INSERTED.Id
            VALUES (@title, @description);
            """, conn);
        cmd.Parameters.AddWithValue("@title", title);
        cmd.Parameters.AddWithValue("@description", description);
        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public static void Update(int id, string title, string description)
    {
        RequireAdmin();
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            UPDATE Courses SET Title = @title, Description = @description WHERE Id = @id;
            """, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@title", title);
        cmd.Parameters.AddWithValue("@description", description);
        conn.Open();
        if (cmd.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Khóa học không còn tồn tại.");
    }

    // Thư mục và thẻ vẫn thuộc về người tạo sau khi xóa khóa.
    public static void Delete(int id)
    {
        RequireAdmin();
        ChangeCourseFolders("""
            UPDATE Folders SET CourseId = NULL, LessonOrder = NULL WHERE CourseId = @id;
            DELETE FROM Courses WHERE Id = @id;
            """, new SqlParameter("@id", id));
    }

    public static void AddLesson(int courseId, int folderId)
    {
        int ownerId = RequireAdmin();
        ChangeCourseFolders("""
            IF NOT EXISTS (SELECT 1 FROM Courses WHERE Id = @courseId)
                THROW 50001, N'Khóa học không còn tồn tại.', 1;

            UPDATE Folders
            SET CourseId = @courseId,
                LessonOrder = (SELECT ISNULL(MAX(LessonOrder), 0) + 1 FROM Folders WHERE CourseId = @courseId),
                StartDate = NULL,
                EndDate = NULL
            WHERE Id = @folderId AND OwnerId = @ownerId AND CourseId IS NULL;

            IF @@ROWCOUNT = 0
                THROW 50002, N'Thư mục này không còn chọn được.', 1;
            """,
            new SqlParameter("@courseId", courseId), new SqlParameter("@folderId", folderId),
            new SqlParameter("@ownerId", ownerId));
    }

    public static void RemoveLesson(int folderId)
    {
        RequireAdmin();
        ChangeCourseFolders("""
            DECLARE @courseId INT = (SELECT CourseId FROM Folders WHERE Id = @folderId);
            IF @courseId IS NULL RETURN;

            UPDATE Folders SET CourseId = NULL, LessonOrder = NULL WHERE Id = @folderId;

            WITH Positions AS (
                SELECT Id, ROW_NUMBER() OVER (ORDER BY LessonOrder, Id) AS Position
                FROM Folders WHERE CourseId = @courseId
            )
            UPDATE f SET LessonOrder = p.Position
            FROM Folders f JOIN Positions p ON p.Id = f.Id
            WHERE f.LessonOrder IS NULL OR f.LessonOrder <> p.Position;
            """, new SqlParameter("@folderId", folderId));
    }

    public static void MoveLesson(int folderId, int step)
    {
        RequireAdmin();
        if (step != -1 && step != 1)
            throw new ArgumentOutOfRangeException(nameof(step));

        ChangeCourseFolders("""
            DECLARE @courseId INT = (SELECT CourseId FROM Folders WHERE Id = @folderId);
            IF @courseId IS NULL RETURN;

            -- Dùng vị trí thực tế để đổi được cả các bài có thứ tự cũ bị thiếu số.
            WITH Positions AS (
                SELECT Id, ROW_NUMBER() OVER (ORDER BY LessonOrder, Id) AS Position
                FROM Folders WHERE CourseId = @courseId
            ),
            Pair AS (
                SELECT currentLesson.Position AS CurrentPosition, neighbor.Position AS NeighborPosition
                FROM Positions currentLesson
                JOIN Positions neighbor ON neighbor.Position = currentLesson.Position + @step
                WHERE currentLesson.Id = @folderId
            )
            UPDATE f SET LessonOrder = CASE p.Position
                WHEN pair.CurrentPosition THEN pair.NeighborPosition
                WHEN pair.NeighborPosition THEN pair.CurrentPosition
                ELSE p.Position
            END
            FROM Folders f JOIN Positions p ON p.Id = f.Id CROSS JOIN Pair pair;
            """, new SqlParameter("@folderId", folderId), new SqlParameter("@step", step));
    }

    private static int RequireAdmin()
    {
        var user = Session.CurrentUser;
        if (user?.IsAdmin != true)
            throw new InvalidOperationException("Chỉ Admin được quản lý khóa học.");

        return user.Id;
    }

    // Khóa tới cuối giao dịch để hai Admin không chèn cùng số bài hoặc đổi bài trong lúc xóa khóa.
    private static void ChangeCourseFolders(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction();
        using var lockCommand = new SqlCommand("""
            DECLARE @result INT;
            EXEC @result = sys.sp_getapplock @Resource = N'CourseFolders',
                @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 5000;
            IF @result < 0
                THROW 50003, N'Khóa học đang được cập nhật. Vui lòng thử lại.', 1;
            """, conn, transaction);
        lockCommand.ExecuteNonQuery();

        using var cmd = new SqlCommand(sql, conn, transaction);
        cmd.Parameters.AddRange(parameters);
        cmd.ExecuteNonQuery();
        transaction.Commit();
    }
}
