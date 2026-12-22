# Quy ước code

**Đặt tên bằng tiếng Anh** cho lớp, hàm, biến, nút, bảng và cột. Viết bằng tiếng Việt cho nội dung hiển thị, thông báo lỗi và chú thích trong code.

## 1. Thư mục và vai trò

```
FlashcardsApp/
├── Program.cs        Chỗ app bắt đầu chạy
├── MainWindow.cs     Cửa sổ chính: menu trái + chỗ hiện màn hình
├── Screens/          Mỗi màn một thư mục riêng, chỉ mở thư mục màn của mình
│   ├── Overview/       OverviewScreen      Tổng quan
│   ├── Folder/         FolderScreen        Thư mục và từ vựng
│   ├── Study/          StudyScreen         Học lật thẻ
│   ├── TypeAnswer/     TypeAnswerScreen    Gõ đáp án
│   ├── Mistake/        MistakeScreen       Sổ lỗi
│   ├── Match/          MatchScreen         Ghép cặp, tùy chọn
│   ├── Course/         CourseScreen        Khóa học
│   ├── Challenge/      ChallengeScreen     Thử thách hằng ngày
│   ├── Rush/           RushScreen          Đua từ
│   ├── Leaderboard/    LeaderboardScreen   Bảng xếp hạng
│   ├── Profile/        ProfileScreen       Hồ sơ người dùng
│   ├── Settings/       SettingsScreen      Cài đặt: tài khoản, chế độ màu
│   └── Admin/          AdminScreen         Quản trị, chỉ Admin thấy; mỗi tab một file:
│                       AdminCoursePanel, AdminSeasonPanel, AdminChallengePanel, AdminUserPanel
├── Dialogs/          Hộp thoại bật lên: LoginDialog, AddCardDialog, ImportWordsDialog
├── Controls/         Nút, khung vẽ tay và màu chung (StudyButton, CardPanel, InputPanel, ProgressRing, HomeRow,
│                     ActivityCard, WordCard, DeckStrip, StatCard, StudyCalendar, ThemeOption, ChipLabel,
│                     AccountButton, AvatarBox, LogoBox, DimPanel, PageLayout, PaintPause, StudyTheme, Icons)
├── Fonts/            Font chữ Inter đi kèm app
├── Assets/           Biểu tượng app
└── Data/             Lớp dữ liệu và mọi câu SQL
                      Lớp chứa dữ liệu: User, Flashcard, Folder, Course, Lesson, RankRow,
                        ChallengeResult, ChallengeDay, UserSummary
                      Đọc ghi: Database, Session, UserStore, FlashcardStore, FolderStore, StudyStore,
                        ActivityStore, CourseStore, ChallengeStore, RushStore, ProfileStore
```

Nhóm đã đặt sẵn tên và tham số cho các hàm chưa viết. Để xem phần việc còn lại, mở **View → Task List** trong Visual Studio và tìm các chú thích `TODO (#số issue)`. Những hàm này trả về danh sách rỗng, `0` hoặc `null` để app vẫn chạy trong lúc nhóm làm từng phần. Giữ tên và tham số vì các màn khác đã gọi chúng.

| Phần | Được làm | Không được làm |
|---|---|---|
| `MainWindow` | Giữ menu, đổi màn bằng `ShowScreen`, chuyển phím tắt (Space, 1–4) cho màn Học | Chứa giao diện hay xử lý riêng của một màn |
| `Screens/` | Kéo thả giao diện, nhận cú bấm, kiểm tra ô nhập, gọi hàm trong `Data/`, hiện kết quả | Viết câu SQL; sửa control của màn khác |
| `Dialogs/` | Hỏi người dùng một việc rồi đóng lại, trả kết quả qua thuộc tính | Tự lưu vào dữ liệu khi màn gọi nó chưa đồng ý |
| `Controls/` | Nút, thẻ vẽ tay, màu và chữ dùng chung (`StudyTheme`) | Đọc hay ghi dữ liệu |
| `Data/` | Lớp dữ liệu (`Flashcard`, `Folder`), mọi câu SQL, đọc ghi cơ sở dữ liệu `Flashcards` trên SQL Server | Gọi `MessageBox` hay đụng tới control trên màn hình |

Giữ thứ tự gọi **`MainWindow` → `Screens/` → `Dialogs/` → `Data/`**. Các lớp trong `Data/` làm việc độc lập với giao diện, nên màn nào cũng có thể gọi chúng.

Nếu cần thêm hàm, gửi tên hàm muốn dùng cho người phụ trách dữ liệu, chẳng hạn `FlashcardStore.CountLearned()`. Trong lúc chờ, dùng tạm vài từ viết sẵn trong code.

`Data/FlashcardStore.cs` vẫn giữ hàm `Load` để các màn đọc từ trong file JSON của bản chạy thử. Khi xong #4, chuyển các màn sang `GetAll()` rồi xóa `Load`, `Save` (xem [03 – Database](03-database.md)).

`Session.CurrentUser` giữ thông tin người đang đăng nhập. Khi cần ID, hàm trong `Data/` tự đọc `Session.CurrentUser.Id`.

## 2. Các màn gọi nhau thế nào

Muốn điều khiển màn khác, gọi hàm `public` của màn đó. Đừng sửa trực tiếp nút hay ô nhập của màn khác. Nhóm dùng các hàm sau.

| Hàm | Nằm ở | Ai gọi | Làm gì |
|---|---|---|---|
| `ShowScreen(screen)` | `MainWindow` | Nút menu, các màn cần chuyển màn | Hiện một màn vào chỗ nội dung |
| `Flip()` | `StudyScreen` | Nút Lật, phím Space | Lật thẻ đang học |
| `Rate(rating)` | `StudyScreen` | 4 nút Quên/Khó/Nhớ/Dễ, phím 1–4 | Lưu mức nhớ, sang thẻ tiếp |
| `StartFolder(folderId)` | `StudyScreen` | Nút Học thư mục này, nút Học ngay | Bắt đầu học một thư mục |
| `Start(cards)` | `TypeAnswerScreen` | Nút Luyện lại ở Sổ lỗi | Luyện gõ một danh sách từ |

Khi thêm hàm để màn khác gọi, cập nhật bảng này và báo người phụ trách màn. Tra các hàm còn lại, kể cả hàm dữ liệu, ở [05 – Danh sách hàm](05-danh-sach-ham.md).

## 3. Hộp thoại

Gọi `ShowDialog()` để mở hộp thoại. Khi hộp thoại đóng, kiểm tra kết quả rồi đọc thuộc tính cần dùng.

```csharp
using var dialog = new AddCardDialog(cards);
if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Card is not null)
{
    FlashcardStore.Add(dialog.Card);
}
```

Trong hộp thoại, kiểm tra ô nhập rồi gán kết quả vào thuộc tính, chẳng hạn `Card`. Đặt `DialogResult = DialogResult.OK` trước khi đóng. Nếu người dùng bấm Hủy, đặt `DialogResult.Cancel`.

## 4. Ví dụ: thêm một từ

**Dữ liệu** (`Data/FlashcardStore.cs`, đầu file có `using Microsoft.Data.SqlClient;`):

```csharp
public static void Add(Flashcard card)
{
    using var conn = new SqlConnection(Database.ConnectionString);
    using var cmd = new SqlCommand(
        "INSERT INTO Flashcards (FolderId, Word, Meaning) VALUES (@folderId, @word, @meaning)", conn);
    cmd.Parameters.AddWithValue("@folderId", card.FolderId);
    cmd.Parameters.AddWithValue("@word", card.Word);
    cmd.Parameters.AddWithValue("@meaning", card.Meaning);
    conn.Open();
    cmd.ExecuteNonQuery();
}
```

**Màn hình** (nút Lưu trong `AddCardDialog`):

```csharp
private void saveButton_Click(object sender, EventArgs e)
{
    string word = wordTextBox.Text.Trim(), meaning = meaningTextBox.Text.Trim();
    if (word == "" || meaning == "") { MessageBox.Show("Bạn chưa nhập đủ từ và nghĩa."); return; }
    try
    {
        if (FlashcardStore.Exists(word, meaning)) { MessageBox.Show("Từ này đã có."); return; }
        FlashcardStore.Add(new Flashcard { Word = word, Meaning = meaning, FolderId = folderId });
        MessageBox.Show("Đã thêm từ.");
    }
    catch (Exception ex)
    {
        MessageBox.Show("Không lưu được dữ liệu. Kiểm tra SQL Server Express đã chạy chưa rồi thử lần nữa.\n\n" + ex.Message);
    }
}
```

## 5. Quy tắc

1. **Câu SQL dùng `@ten`** cho chữ người dùng gõ, không cộng chuỗi. Gõ `don't` là câu cộng chuỗi hỏng ngay, và chữ có dấu không cần thêm `N` khi đi qua `@ten`.
2. **Luôn khai báo `conn`, `cmd` và `reader` bằng `using var`** để dọn tài nguyên tự động. Nếu cứ mở mà quên đóng, các kết nối SQL Server bị giữ lại cho đến khi hết chỗ và app báo lỗi.
3. **Không để `catch { }` trống.** Khi gọi `Data/`, màn hình chịu trách nhiệm bắt lỗi và hiển thị thông báo tiếng Việt dễ hiểu. Lớp trong `Data/` không tự hiện thông báo.
4. **Xóa thì hỏi lại**: *"Bạn có chắc muốn xóa từ này?"*
5. **Kéo thả bằng Designer**, không gõ tay vào `.Designer.cs`. Commit đủ các file của màn: `.cs`, `.Designer.cs`, `.resx` nếu có.
6. **Mọi file dùng `namespace FlashcardsApp;`**, dù nằm ở thư mục nào. Tạo file trong thư mục con (ví dụ chuột phải `Screens/Study` → **Add → New Item**), Visual Studio tự ghi `namespace FlashcardsApp.Screens.Study`: sửa ngay thành `namespace FlashcardsApp;`, nếu không file đó sẽ không gọi được các lớp khác. Với màn mới, sửa cả file `.cs` lẫn `.Designer.cs`.
7. **Mỗi lớp nằm trong một file** cùng tên. Ví dụ, lớp `FolderStore` nằm trong `FolderStore.cs`.
8. **Lấy màu từ `StudyTheme`** (`Controls/StudyTheme.cs`) để các màn dùng chung bảng màu. Đừng gõ mã màu riêng trong từng màn. Chữ cũng vậy: trong Designer cứ để Segoe UI, lúc chạy app tự đổi sang Inter; khi tự vẽ chữ thì dùng `StudyTheme.CreateFont(cỡ, kiểu)`.

## 6. Đặt tên

| Cái gì | Cách đặt | Ví dụ |
|---|---|---|
| Lớp, hàm, thuộc tính | Tiếng Anh, viết hoa chữ đầu mỗi từ | `FlashcardStore`, `GetAll()`, `WrongCount` |
| Hàm | Bắt đầu bằng động từ | `Add()`, `Delete()`, `CheckAnswer()` |
| Biến, tham số | Tiếng Anh, chữ đầu viết thường | `folderId`, `answer`, `cards` |
| Màn hình | Tên + `Screen`, nằm trong `Screens/<Tên>/` | `Screens/Study/StudyScreen.cs` |
| Hộp thoại | Tên + `Dialog`, nằm trong `Dialogs/` | `AddCardDialog`, `ImportWordsDialog` |
| Lớp đọc ghi dữ liệu | Tên + `Store`, nằm trong `Data/` | `FolderStore`, `StudyStore` |
| Nút, ô trên màn hình | Tên + loại, đặt ngay khi kéo vào | `saveButton`, `wordTextBox`, `folderListBox` |
| Hàm sự kiện | Để Visual Studio tự tạo: tên control + `_` + sự kiện | `saveButton_Click`, `searchTextBox_TextChanged` |
| Bảng, cột SQL | Bảng số nhiều, cột viết hoa chữ đầu | `Flashcards`, `FolderId`, `CardProgress` |

Đặt tên control trong ô **(Name)** ở cửa sổ Properties **trước** khi nhấp đúp tạo sự kiện. Đổi tên sau thì hàm sự kiện vẫn giữ tên cũ như `button1_Click`.

## 7. Trình bày code

Visual Studio đọc `.editorconfig` ở gốc repo để thụt lề 4 dấu cách, giữ mã hóa UTF-8 cho tiếng Việt và dùng kiểu xuống dòng Windows. Trước khi gửi code, bấm **Ctrl+K, Ctrl+D** để căn lại cả file.

Viết chú thích ngắn bằng tiếng Việt. Dùng chú thích để giải thích lý do đằng sau đoạn code.

```csharp
// Đổi chỗ thẻ đầu nếu trùng thẻ vừa học, để không gặp cùng một từ hai lần liền
```

## 8. Thêm màn hoặc hộp thoại mới

1. Màn mới: tạo thư mục trong `Screens/`, chuột phải thư mục → **Add → User Control (Windows Forms)**. Hộp thoại mới: chuột phải `Dialogs/` → **Add → Form (Windows Forms)**.
2. Sửa dòng `namespace` trong cả 2 file thành `namespace FlashcardsApp;` (quy tắc 6).
3. Thêm 2 dòng vào cuối `FlashcardsApp.csproj` để file `.Designer.cs` nằm gọn dưới file `.cs` và nhấp đúp mở thẳng Designer:

```xml
<Compile Update="Dialogs\ImportWordsDialog.cs" SubType="Form" />
<Compile Update="Dialogs\ImportWordsDialog.Designer.cs" DependentUpon="ImportWordsDialog.cs" />
```

Màn hình thì ghi `SubType="UserControl"` thay cho `"Form"`.

## 9. Trước khi gửi code

- [ ] F5 chạy được, đã thử cả lúc nhập đúng, nhập sai, để trống.
- [ ] Màn hình mình sửa vẫn mở được trong Designer.
- [ ] Không viết câu SQL ngoài `Data/`, không sửa file của màn khác.
- [ ] Đã thử bằng cả tài khoản `admin` và `lan` nếu màn có chỗ khác nhau giữa Admin và User.
- [ ] Đã bấm Ctrl+K, Ctrl+D để căn lại code.
- [ ] `git status` không có `bin/`, `obj/`, `.vs/`, `.csproj.user`.
