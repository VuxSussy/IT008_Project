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
            ORDER BY d.LessonOrder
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
        for (int i = 0; i < lessons.Count; i++)
        {
            lessons[i].IsUnlocked = isAdmin || i == 0 || (lessons[i - 1].IsUnlocked && lessons[i - 1].IsDone);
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

    // ===== Admin soạn khóa học (#40) =====

    public static void Add(string title, string description)
    {
        // TODO (#40): INSERT INTO Courses (Title, Description) VALUES (@title, @description)
    }

    public static void Update(int id, string title, string description)
    {
        // TODO (#40): UPDATE Courses SET Title = @title, Description = @description WHERE Id = @id
    }

    // Xóa khóa: các bài thành thư mục thường (CourseId về NULL), từ trong bài vẫn còn.
    public static void Delete(int id)
    {
        // TODO (#40): UPDATE Folders SET CourseId = NULL, LessonOrder = NULL WHERE CourseId = @id; rồi DELETE FROM Courses WHERE Id = @id
    }

    // Gắn một thư mục của Admin vào khóa, thành bài cuối. Thư mục đang có ngày theo mùa thì xóa ngày đó.
    public static void AddLesson(int courseId, int folderId)
    {
        // TODO (#40): LessonOrder = (MAX(LessonOrder) của khóa) + 1, StartDate = NULL, EndDate = NULL
    }

    // Gỡ bài khỏi khóa, thư mục vẫn còn. Các bài sau dồn lên một số.
    public static void RemoveLesson(int folderId)
    {
        // TODO (#40)
    }

    // Đổi chỗ bài với bài ngay trên (step = -1) hoặc ngay dưới (step = 1).
    public static void MoveLesson(int folderId, int step)
    {
        // TODO (#40): tìm bài có LessonOrder = LessonOrder hiện tại + step trong cùng khóa, đổi LessonOrder của hai bài
    }
}
