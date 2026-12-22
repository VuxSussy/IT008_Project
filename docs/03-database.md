# Database

Mỗi thành viên cài **SQL Server Express** trên máy của mình. Khi chạy, app tự tạo cơ sở dữ liệu `Flashcards` trên SQL Server Express.

Nhóm chọn SQL Server vì app có dữ liệu dùng chung giữa các tài khoản. Admin soạn khóa học và thử thách cho User, còn User thi đua trên cùng bảng xếp hạng. Đây cũng là hệ quản trị cơ sở dữ liệu được dạy trong môn CSDL ở UIT.

Sơ đồ dưới đây mô tả 9 bảng.

```
Users ─┬─ có nhiều ─ Folders ─── có nhiều ─ Flashcards
       │               │  (thư mục của Admin có thể là
       │               │   một bài trong Courses, hoặc
       │               │   thư mục theo mùa)
       │             Courses
       │
       ├─ có nhiều ─ CardProgress   (mức nhớ của từng người với từng từ)
       ├─ có nhiều ─ StudyDays      (ngày nào có học, để tính chuỗi ngày)
       ├─ có nhiều ─ ChallengeResults (điểm thử thách hằng ngày)
       └─ có nhiều ─ RushResults    (điểm Đua từ)

DailyChallenges: lịch thử thách Admin soạn, mỗi ngày trỏ tới một thư mục
```

![Sơ đồ 9 bảng: cột, khóa chính, khóa ngoại](assets/data/data.png)

## Bảng Users (tài khoản)

| Cột | Kiểu | Chứa gì |
|---|---|---|
| `Id` | INT, máy tự đánh | |
| `Username` | NVARCHAR(50), không trùng | Tên đăng nhập. Luồng đăng ký so tên không phân biệt hoa thường nên "Lan" trùng "lan" |
| `PasswordHash` | VARCHAR(128) | Bản băm PBKDF2-HMAC-SHA256 có salt riêng. Mật khẩu của tài khoản cũ được chuyển sang định dạng này sau lần đăng nhập thành công |
| `Role` | VARCHAR(10) | `'Admin'` hoặc `'User'`. Đăng ký trong app luôn là User |
| `Rating` | INT, mặc định 0 | Điểm trình độ (#46, tùy chọn). 0 là chưa có |
| `CreatedAt` | DATETIME2, mặc định giờ tạo | |

Đăng ký lưu tài khoản và thư mục **Chưa phân loại** trong cùng một transaction. Người dùng đổi mật khẩu trong màn Cài đặt. Admin có thể đặt lại mật khẩu của tài khoản User về "123456".

## Bảng Courses (khóa học)

| Cột | Kiểu | Chứa gì |
|---|---|---|
| `Id` | INT, máy tự đánh | |
| `Title` | NVARCHAR(100) | Tên khóa |
| `Description` | NVARCHAR(500), mặc định `''` | Mô tả |

Mỗi bài học dùng một thư mục của Admin có `CourseId` và `LessonOrder` (xem bảng Folders). Các từ nằm trong thư mục của bài.

## Bảng Folders (thư mục)

| Cột | Kiểu | Chứa gì |
|---|---|---|
| `Id` | INT, máy tự đánh | |
| `Name` | NVARCHAR(100) | Tên thư mục. Một người không có hai thư mục trùng tên |
| `OwnerId` | INT, trỏ tới `Users.Id` | Ai tạo thư mục |
| `IsDefault` | BIT, mặc định 0 | 1 là "Chưa phân loại" của người đó: không đổi tên, không xóa |
| `CourseId` | INT, được để trống, trỏ tới `Courses.Id` | Có số thì thư mục này là một bài trong khóa |
| `LessonOrder` | INT, được để trống | Bài số mấy trong khóa: 1, 2, 3... |
| `StartDate`, `EndDate` | DATE, được để trống | Thư mục theo mùa (#43): User thấy từ ngày đầu tới hết ngày cuối |

Mỗi thư mục thuộc đúng một loại: thư mục thường, bài trong khóa hoặc thư mục theo mùa. Khi gắn thư mục vào khóa, bỏ ngày theo mùa. Khi đặt ngày theo mùa, gỡ thư mục khỏi khóa (`CourseStore.AddLesson`, `FolderStore.SetSeason`).

**Ai thấy thư mục nào:**

| Người xem | Thấy |
|---|---|
| User | Thư mục của mình, bài trong khóa đã mở (`CourseStore.GetUnlockedFolderIds`), thư mục theo mùa đang diễn ra |
| Admin | Mọi thư mục của Admin, kể cả bài còn khóa với User |

Admin có thể soạn bài trước trong thư mục chưa gắn vào khóa và chưa đặt ngày theo mùa. User chưa thấy thư mục đó.

## Bảng Flashcards (từ vựng)

| Cột | Kiểu | Chứa gì | Ví dụ |
|---|---|---|---|
| `Id` | INT, máy tự đánh | | 15 |
| `FolderId` | INT, trỏ tới `Folders.Id` | Nằm trong thư mục nào | 2 |
| `Word` | NVARCHAR(100) | Từ tiếng Anh, bắt buộc | curious |
| `Meaning` | NVARCHAR(255) | Nghĩa tiếng Việt, bắt buộc | tò mò |
| `Pronunciation` | NVARCHAR(100), mặc định `''` | Phiên âm | /ˈkjʊəriəs/ |
| `Example`, `ExampleTranslation`, `MemoryNote` | NVARCHAR(500), mặc định `''` | Câu ví dụ, câu dịch, mẹo nhớ | |

Từ thuộc về người sở hữu thư mục. Bảng `CardProgress` lưu mức nhớ của từng người.

## Bảng CardProgress (mức nhớ của từng người)

| Cột | Kiểu | Chứa gì |
|---|---|---|
| `UserId` | INT, trỏ tới `Users.Id` | Ai học |
| `CardId` | INT, trỏ tới `Flashcards.Id` | Học từ nào. Xóa từ thì dòng này tự xóa theo |
| `LastRating` | INT | 1 Quên · 2 Khó · 3 Nhớ · 4 Dễ |
| `WrongCount` | INT, mặc định 0 | Đã sai mấy lần |
| `LastWrongAnswer` | NVARCHAR(100), mặc định `''` | Chữ gõ sai lần gần nhất |

Mỗi cặp (`UserId`, `CardId`) có tối đa một dòng. Nếu chưa có dòng, thẻ được tính là chưa học (mức nhớ 0). **Sổ lỗi** gồm các từ có `LastRating` là 1 hoặc 2 của người đang đăng nhập. Từ được tính là **đã nhớ** khi `LastRating` từ 3 trở lên.

## Bảng StudyDays (ngày có học)

| Cột | Kiểu | Chứa gì |
|---|---|---|
| `UserId` | INT | |
| `Day` | DATE | Một ngày có học, thử thách hoặc đua từ |

Mỗi người có một dòng cho mỗi ngày đã học. `ActivityStore.MarkToday()` thêm dòng hôm nay nếu chưa có. Các hàm `StudyStore.SaveResult`, `ChallengeStore.UpdateScore` và `RushStore.Save` đều gọi hàm này.

## Bảng DailyChallenges (lịch thử thách do Admin soạn)

| Cột | Kiểu | Chứa gì |
|---|---|---|
| `Day` | DATE, không trùng | Ngày |
| `FolderId` | INT, trỏ tới `Folders.Id` | Lấy 10 từ từ thư mục này |

Nếu ngày đó chưa có dòng trong bảng, app dùng chế độ "Tự chọn" và lấy từ mọi bài trong khóa học cùng các thư mục theo mùa đang diễn ra. Khi Admin chọn lại "Tự chọn", app xóa dòng của ngày đó.

## Bảng ChallengeResults (điểm thử thách)

| Cột | Kiểu | Chứa gì |
|---|---|---|
| `UserId` | INT | |
| `Day` | DATE | |
| `Score` | INT | Số từ đúng |
| `Total` | INT | Số từ của thử thách, thường là 10 |
| `Seconds` | INT | Thời gian làm |

Mỗi người chỉ có một lượt mỗi ngày. Bấm Bắt đầu thì app tạo dòng với điểm 0. App cập nhật điểm sau mỗi từ và giữ nguyên điểm đã ghi nếu người chơi thoát giữa chừng. Bảng xếp hạng chỉ tính User, ưu tiên điểm cao rồi đến thời gian ngắn hơn khi bằng điểm.

## Bảng ChallengeAnswers (chi tiết thử thách)

App tự thêm bảng này khi mở, kể cả với cơ sở dữ liệu đã có. Khóa chính gồm `UserId`, `Day`, `Position`. Hai cột đầu trỏ đến lượt tương ứng trong `ChallengeResults`. Mỗi dòng lưu `CardId`, bản sao `Word` lúc bắt đầu và `IsCorrect` (NULL nếu chưa trả lời). Bản sao giữ nguyên nội dung kết quả cũ khi thẻ được sửa hoặc xóa. Với lượt tạo trước khi có bảng này, người chơi vẫn xem được điểm, nhưng chưa có chi tiết từng từ.

## Bảng RushResults (điểm Đua từ)

| Cột | Kiểu | Chứa gì |
|---|---|---|
| `Id` | INT, máy tự đánh | |
| `UserId` | INT | |
| `Score` | INT | Số từ gõ đúng trong một lượt |
| `PlayedAt` | DATETIME2, mặc định giờ chơi | |

Người chơi có thể chơi nhiều lượt. Mỗi lượt lưu thành một dòng và kỷ lục lấy từ `MAX(Score)`. Đua từ không ghi vào Sổ lỗi.

## Lớp `Flashcard` (`Data/Flashcard.cs`)

Ba cột mức nhớ vẫn là thuộc tính của lớp, nhưng đọc từ `CardProgress` của người đang đăng nhập. Bỏ `NextReviewAt` và `CommonMistake`; `IsLearned`, `Category` tính sẵn, không lưu. Code cũ đang gán `IsLearned`, `Category`, `NextReviewAt` trong `MainWindow.cs` và `AddCardDialog.cs`: xóa các dòng đó cùng lúc đổi lớp, nếu không app không build được.

```csharp
public sealed class Flashcard
{
    public int Id { get; set; }
    public int FolderId { get; set; }
    public string Word { get; set; } = "";
    public string Meaning { get; set; } = "";
    public string Pronunciation { get; set; } = "";
    public string Example { get; set; } = "";
    public string ExampleTranslation { get; set; } = "";
    public string MemoryNote { get; set; } = "";

    // Đọc từ CardProgress của người đang đăng nhập; chưa học thì 0, 0, ""
    public int LastRating { get; set; }
    public int WrongCount { get; set; }
    public string LastWrongAnswer { get; set; } = "";

    public bool IsLearned => LastRating >= 3;
    public string Category => Word.Contains(' ') ? "CỤM TỪ" : "TỪ VỰNG";
}
```

Đặt `MaxLength` trong `AddCardDialog` theo độ dài cột: Từ 100, Nghĩa 255, Phiên âm 100, Câu ví dụ, Câu dịch và Mẹo nhớ 500. Giới hạn ngay ở ô nhập giúp tránh lỗi SQL Server khi nội dung dài hơn cột.

## Cài đặt trên mỗi máy

1. Cài **SQL Server 2022 Express** (miễn phí). Chọn kiểu cài **Basic**. Tên máy chủ mặc định là `.\SQLEXPRESS`.
2. Cài **SQL Server Management Studio** (SSMS) để mở dữ liệu ra xem.
3. Bấm F5. Lần đầu app tự tạo cơ sở dữ liệu `Flashcards`, 9 bảng và dữ liệu mẫu.

Để tạo lại dữ liệu từ đầu, mở SSMS, nhấp chuột phải vào `Flashcards`, chọn **Delete**, đánh dấu **Close existing connections** rồi bấm **OK**. Sau đó bấm F5 để app tạo lại cơ sở dữ liệu.

## Tạo bảng và dữ liệu mẫu (`Data/Database.cs`)

`Data/Database.cs` chứa câu lệnh tạo bảng, thêm dữ liệu mẫu và nâng cấp cơ sở dữ liệu cũ. `EnsureCreated` kết nối vào `master` để tạo `Flashcards` nếu cần. Ví dụ ban đầu bên dưới minh họa cách tạo bảng và thêm dữ liệu mẫu.

```csharp
using Microsoft.Data.SqlClient;

public static class Database
{
    // Máy nào đặt tên khác .\SQLEXPRESS thì sửa ở đây, nhưng đừng commit dòng đã sửa
    const string Server = @".\SQLEXPRESS";

    // Mọi lớp ...Store mở kết nối bằng chuỗi này
    public static string ConnectionString =>
        $"Server={Server};Database=Flashcards;Trusted_Connection=True;TrustServerCertificate=True";

    static string MasterConnectionString =>
        $"Server={Server};Database=master;Trusted_Connection=True;TrustServerCertificate=True";

    // Gọi một lần trong Program.cs, trước khi mở hộp đăng nhập
    public static void EnsureCreated()
    {
        using (var master = new SqlConnection(MasterConnectionString))
        {
            master.Open();
            using var check = new SqlCommand("SELECT DB_ID('Flashcards')", master);
            if (check.ExecuteScalar() is not DBNull) return; // đã có thì thôi
            using var create = new SqlCommand("CREATE DATABASE Flashcards", master);
            create.ExecuteNonQuery();
        }

        using var conn = new SqlConnection(ConnectionString);
        conn.Open();
        using var cmd = new SqlCommand(CreateTablesSql + SampleDataSql, conn);
        cmd.ExecuteNonQuery();
    }

    const string CreateTablesSql = """
        CREATE TABLE Users (
            Id           INT IDENTITY PRIMARY KEY,           -- máy tự đánh số
            Username     NVARCHAR(50)  NOT NULL UNIQUE,
            PasswordHash VARCHAR(64)   NOT NULL,
            Role         VARCHAR(10)   NOT NULL DEFAULT 'User' CHECK (Role IN ('Admin', 'User')),
            Rating       INT           NOT NULL DEFAULT 0,
            CreatedAt    DATETIME2     NOT NULL DEFAULT SYSDATETIME()
        );

        CREATE TABLE Courses (
            Id          INT IDENTITY PRIMARY KEY,
            Title       NVARCHAR(100) NOT NULL,
            Description NVARCHAR(500) NOT NULL DEFAULT ''
        );

        CREATE TABLE Folders (
            Id          INT IDENTITY PRIMARY KEY,
            Name        NVARCHAR(100) NOT NULL,
            OwnerId     INT NOT NULL REFERENCES Users(Id),
            IsDefault   BIT NOT NULL DEFAULT 0,
            CourseId    INT NULL REFERENCES Courses(Id),
            LessonOrder INT NULL,
            StartDate   DATE NULL,
            EndDate     DATE NULL,
            UNIQUE (OwnerId, Name)                            -- một người không có 2 thư mục trùng tên
        );

        CREATE TABLE Flashcards (
            Id                 INT IDENTITY PRIMARY KEY,
            FolderId           INT NOT NULL REFERENCES Folders(Id),
            Word               NVARCHAR(100) NOT NULL,
            Meaning            NVARCHAR(255) NOT NULL,
            Pronunciation      NVARCHAR(100) NOT NULL DEFAULT '',
            Example            NVARCHAR(500) NOT NULL DEFAULT '',
            ExampleTranslation NVARCHAR(500) NOT NULL DEFAULT '',
            MemoryNote         NVARCHAR(500) NOT NULL DEFAULT ''
        );

        CREATE TABLE CardProgress (
            UserId          INT NOT NULL REFERENCES Users(Id),
            CardId          INT NOT NULL REFERENCES Flashcards(Id) ON DELETE CASCADE, -- xóa từ thì xóa luôn mức nhớ
            LastRating      INT NOT NULL,
            WrongCount      INT NOT NULL DEFAULT 0,
            LastWrongAnswer NVARCHAR(100) NOT NULL DEFAULT '',
            PRIMARY KEY (UserId, CardId)
        );

        CREATE TABLE StudyDays (
            UserId INT  NOT NULL REFERENCES Users(Id),
            Day    DATE NOT NULL,
            PRIMARY KEY (UserId, Day)
        );

        CREATE TABLE DailyChallenges (
            Day      DATE PRIMARY KEY,
            FolderId INT NOT NULL REFERENCES Folders(Id) ON DELETE CASCADE
        );

        CREATE TABLE ChallengeResults (
            UserId  INT  NOT NULL REFERENCES Users(Id),
            Day     DATE NOT NULL,
            Score   INT  NOT NULL DEFAULT 0,
            Total   INT  NOT NULL,
            Seconds INT  NOT NULL DEFAULT 0,
            PRIMARY KEY (UserId, Day)                         -- mỗi người mỗi ngày một lượt
        );

        CREATE TABLE RushResults (
            Id       INT IDENTITY PRIMARY KEY,
            UserId   INT NOT NULL REFERENCES Users(Id),
            Score    INT NOT NULL,
            PlayedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
        );
        """;

    // 3 tài khoản mẫu, mật khẩu đều là 123456:
    //   Id 1 admin (Admin), Id 2 lan (User), Id 3 minh (User)
    // Ví dụ seed theo định dạng cũ. Database.cs hiện tạo dữ liệu mẫu bằng PasswordHash.Create.
    const string SampleDataSql = """
        INSERT INTO Users (Username, PasswordHash, Role) VALUES
            ('admin', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin:123456'), 2), 'Admin'),
            ('lan',   CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'lan:123456'),   2), 'User'),
            ('minh',  CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'minh:123456'),  2), 'User');

        -- Mỗi người một thư mục "Chưa phân loại"
        INSERT INTO Folders (Name, OwnerId, IsDefault) VALUES
            (N'Chưa phân loại', 1, 1), (N'Chưa phân loại', 2, 1), (N'Chưa phân loại', 3, 1);

        -- Khóa học mẫu: 3 bài là 3 thư mục của admin (Id 4, 5, 6)
        INSERT INTO Courses (Title, Description) VALUES (N'Tiếng Anh giao tiếp', N'Từ vựng hằng ngày');
        INSERT INTO Folders (Name, OwnerId, CourseId, LessonOrder) VALUES
            (N'Bài 1 · Daily life', 1, 1, 1),
            (N'Bài 2 · At work',    1, 1, 2),
            (N'Bài 3 · Travel',     1, 1, 3);

        INSERT INTO Flashcards (FolderId, Word, Meaning, Pronunciation, Example, ExampleTranslation) VALUES
            (4, N'curious', N'tò mò', N'/ˈkjʊəriəs/', N'She is curious about everything.', N'Cô ấy tò mò về mọi thứ.'),
            (4, N'commute', N'đi làm hằng ngày', N'/kəˈmjuːt/', N'', N'');
            -- ... thêm cho đủ 30 từ, mỗi bài 10 từ
        """;
}
```

Gọi trong `Program.cs`:

```csharp
Database.EnsureCreated();
// rồi mở LoginDialog (#36); đăng nhập đúng mới Application.Run(new MainWindow())
```

Ghi nhớ khi viết dữ liệu mẫu và câu SQL:

- Chữ có dấu phải có `N` đứng trước: `N'tò mò'`. Quên `N` thì lưu thành "t? m?". Truyền bằng `@tham số` từ C# thì không cần.
- Chữ có dấu nháy gõ 2 lần: `N'don''t'`.
- Cột để trống lưu `''`, không lưu `NULL` (trừ các cột ghi "được để trống" ở trên), nên đọc chỉ cần `reader.GetString(...)`.
- Lấy `Id` vừa tạo: thêm `; SELECT SCOPE_IDENTITY();` sau câu `INSERT` rồi gọi `ExecuteScalar()`.
- Ngày hôm nay trong SQL: `CAST(GETDATE() AS DATE)`.
- Sửa dữ liệu mẫu xong thì xóa cơ sở dữ liệu `Flashcards` trong SSMS rồi bấm F5.

## Học xong một thẻ thì ghi gì (`StudyStore.SaveResult`)

Tìm dòng `CardProgress` theo người đang đăng nhập và thẻ vừa học. Nếu chưa có dòng, thêm mới. Nếu đã có, cập nhật dòng đó.

| Người học | `LastRating` | `WrongCount` | `LastWrongAnswer` |
|---|---|---|---|
| Chọn Quên / Khó | 1 / 2 | cộng 1 | giữ nguyên |
| Gõ sai (Gõ đáp án, Thử thách) | 1 | cộng 1 | chữ vừa gõ |
| Chọn Nhớ / Dễ, hoặc gõ đúng | 3 / 4 | giữ nguyên | để trống |

```csharp
const string sql = """
    IF EXISTS (SELECT 1 FROM CardProgress WHERE UserId = @userId AND CardId = @cardId)
        UPDATE CardProgress
        SET LastRating = @rating,
            WrongCount = WrongCount + CASE WHEN @rating <= 2 THEN 1 ELSE 0 END,
            LastWrongAnswer = CASE WHEN @rating >= 3 THEN '' ELSE ISNULL(@typed, LastWrongAnswer) END
        WHERE UserId = @userId AND CardId = @cardId
    ELSE
        INSERT INTO CardProgress (UserId, CardId, LastRating, WrongCount, LastWrongAnswer)
        VALUES (@userId, @cardId, @rating, CASE WHEN @rating <= 2 THEN 1 ELSE 0 END, ISNULL(@typed, ''))
    """;
// @typed: truyền DBNull.Value khi typedAnswer là null
```

Ghi xong gọi `ActivityStore.MarkToday()`.

## Đọc từ kèm mức nhớ (ví dụ `FlashcardStore.GetByFolder`)

Từ nằm ở `Flashcards`, mức nhớ nằm ở `CardProgress`. Dùng `LEFT JOIN` để từ chưa học vẫn hiện, với mức nhớ 0:

```csharp
public static List<Flashcard> GetByFolder(int folderId)
{
    var cards = new List<Flashcard>();
    using var conn = new SqlConnection(Database.ConnectionString);
    using var cmd = new SqlCommand("""
        SELECT f.Id, f.FolderId, f.Word, f.Meaning, f.Pronunciation, f.Example, f.ExampleTranslation, f.MemoryNote,
               ISNULL(p.LastRating, 0), ISNULL(p.WrongCount, 0), ISNULL(p.LastWrongAnswer, '')
        FROM Flashcards f
        LEFT JOIN CardProgress p ON p.CardId = f.Id AND p.UserId = @userId
        WHERE f.FolderId = @folderId
        """, conn);
    cmd.Parameters.AddWithValue("@userId", Session.CurrentUser!.Id);
    cmd.Parameters.AddWithValue("@folderId", folderId);
    conn.Open();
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
```

`GetAll` giống vậy, đổi `WHERE` thành các thư mục người đó được thấy (xem "Ai thấy thư mục nào"). Sổ lỗi (`StudyStore.GetMistakes`) dùng `JOIN` thường thay cho `LEFT JOIN`, thêm `WHERE p.LastRating IN (1, 2) ORDER BY p.WrongCount DESC`.

## Đếm từ đã nhớ của mỗi bài (`CourseStore.GetLessons`)

```sql
SELECT d.Id, d.Name, d.LessonOrder,
       COUNT(f.Id)                                         AS WordCount,
       COUNT(CASE WHEN p.LastRating >= 3 THEN 1 END)       AS LearnedCount
FROM Folders d
LEFT JOIN Flashcards f   ON f.FolderId = d.Id
LEFT JOIN CardProgress p ON p.CardId = f.Id AND p.UserId = @userId
WHERE d.CourseId = @courseId
GROUP BY d.Id, d.Name, d.LessonOrder
ORDER BY d.LessonOrder
```

Bài 1 luôn mở. Bài sau mở khi bài trước đã nhớ từ 80% số từ trở lên (`Lesson.IsDone`). Admin thấy mọi bài đều mở.

## Chuỗi ngày học (`ActivityStore.GetStreak`)

Đọc các ngày đã học theo thứ tự mới nhất trước rồi đếm lùi đến ngày đầu tiên bị gián đoạn. Nếu hôm nay chưa học, bắt đầu từ hôm qua để chuỗi chưa về 0 vào đầu ngày.

```csharp
// days: SELECT Day FROM StudyDays WHERE UserId = @userId ORDER BY Day DESC
var expected = DateTime.Today;
if (days.Count > 0 && days[0] < expected) expected = expected.AddDays(-1);
int streak = 0;
foreach (var day in days)
{
    if (day != expected) break;
    streak++;
    expected = expected.AddDays(-1);
}
return streak;
```

## Viết câu SQL bằng `SqlClient`

Các lớp `...Store` dùng `SqlConnection` và `SqlCommand` trong gói `Microsoft.Data.SqlClient` (`using Microsoft.Data.SqlClient;`). Visual Studio tự tải gói khi build vì `FlashcardsApp.csproj` đã khai báo sẵn. Theo [02 – Quy ước code](02-quy-uoc-code.md), dùng `@tham số` và luôn khai báo bằng `using var`.

Với tham số có thể là `null`, chẳng hạn `folderId` của `ChallengeStore.SetFolder`, truyền `(object?)folderId ?? DBNull.Value`.

`FlashcardStore.Exists` so từ và nghĩa theo collation của cơ sở dữ liệu. `UserStore.Login` và `UserStore.Register` chỉ định collation không phân biệt hoa thường cho tên đăng nhập.
