# Danh sách hàm

Tra các hàm theo file để biết hàm làm gì, chỗ nào gọi và thuộc issue nào. Bảng bỏ qua hàm vẽ và hàm sự kiện do Visual Studio tạo, chẳng hạn `saveButton_Click` và `OnPaint`.

Cột **Tình trạng** dựa trên nhánh `main`.

- **Đã có**: đã viết xong, gọi được.
- **Có khung** nghĩa là đã có tên và tham số, còn phần xử lý chưa viết. Giữ nguyên tên và tham số vì chỗ khác đã gọi hàm này.
- **Chưa có**: chưa có trong code.

Chữ ký của các hàm `public` là phần nhóm đã thống nhất để các màn và lớp gọi lẫn nhau. Nếu cần đổi tên, tham số hoặc kiểu trả về, hãy cập nhật tài liệu này trước rồi báo người đang gọi hàm. Mục ghi "(riêng)" là hàm `private` dùng trong một file. Nếu issue chưa ấn định tên, người làm có thể dùng tên khác.

## 1. Dữ liệu (`Data/`)

Chỉ các lớp trong `Data/` được viết SQL. Các hàm dữ liệu có thể ném lỗi nếu không kết nối được với SQL Server. Màn gọi hàm chịu trách nhiệm bắt lỗi và báo cho người dùng (xem [02 – Quy ước code](02-quy-uoc-code.md), quy tắc 3).

### `Database` (`Data/Database.cs`)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `EnsureCreated()` | `void` | Chưa có cơ sở dữ liệu `Flashcards` thì tạo, tạo 9 bảng, thêm 3 tài khoản, 1 khóa học và 30 từ mẫu | `Program.cs`, trước hộp đăng nhập | [#4](https://github.com/VuxSussy/IT008_Project/issues/4) | Có khung |
| `ConnectionString` (thuộc tính) | `string` | Chuỗi kết nối tới `Flashcards` trên `.\SQLEXPRESS` | Mọi lớp `...Store` | [#4](https://github.com/VuxSussy/IT008_Project/issues/4) | Đã có |

### `FlashcardStore` (`Data/FlashcardStore.cs`)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `GetAll()` | `List<Flashcard>` | Lấy tất cả từ | Màn Học, Tổng quan, Gõ đáp án, Ghép cặp | [#4](https://github.com/VuxSussy/IT008_Project/issues/4) | Có khung |
| `GetByFolder(folderId)` | `List<Flashcard>` | Lấy các từ của một thư mục | Màn Thư mục, `StudyScreen.StartFolder` | [#4](https://github.com/VuxSussy/IT008_Project/issues/4) | Có khung |
| `Add(card)` | `void` | Thêm một từ | `AddCardDialog`, `ImportWordsDialog` | [#7](https://github.com/VuxSussy/IT008_Project/issues/7) | Chưa có |
| `Update(card)` | `void` | Sửa một từ (tìm theo `card.Id`) | Màn Thư mục, nút sửa trong bảng từ | [#7](https://github.com/VuxSussy/IT008_Project/issues/7) | Chưa có |
| `Delete(id)` | `void` | Xóa một từ | Màn Thư mục, nút xóa trong bảng từ | [#7](https://github.com/VuxSussy/IT008_Project/issues/7) | Chưa có |
| `Exists(word, meaning)` | `bool` | `true` nếu đã có từ trùng cả từ lẫn nghĩa, không phân biệt hoa thường (so bằng C#, không so trong SQL) | `AddCardDialog`, `ImportWordsDialog` | [#7](https://github.com/VuxSussy/IT008_Project/issues/7) | Chưa có |
| `Load(path)`, `Save(path, cards)` | | Đọc ghi file JSON của bản chạy thử. Bỏ khi đã có `GetAll()`; trước khi bỏ, đổi chỗ gọi trong `MainWindow` và `OverviewScreen` | `OverviewScreen.ShowNumbers` | [#4](https://github.com/VuxSussy/IT008_Project/issues/4) | Đã có, sẽ bỏ |

### `FolderStore` (`Data/FolderStore.cs`)

Thư mục số 1 "Chưa phân loại" không đổi tên, không xóa được.

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `GetAll()` | `List<Folder>` | Lấy tất cả thư mục | Màn Thư mục, Tổng quan (đếm số thư mục), ô chọn thư mục ở màn Học | [#4](https://github.com/VuxSussy/IT008_Project/issues/4) | Có khung |
| `Add(name)` | `void` | Tạo thư mục mới | Màn Thư mục, nút Thư mục mới | [#7](https://github.com/VuxSussy/IT008_Project/issues/7) | Chưa có |
| `Rename(id, name)` | `void` | Đổi tên thư mục | Màn Thư mục, nút đổi tên | [#7](https://github.com/VuxSussy/IT008_Project/issues/7) | Chưa có |
| `Delete(id)` | `void` | Chuyển các từ trong thư mục về thư mục số 1, rồi xóa thư mục | Màn Thư mục, nút thùng rác | [#7](https://github.com/VuxSussy/IT008_Project/issues/7) | Chưa có |

### `StudyStore` (`Data/StudyStore.cs`)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `SaveResult(cardId, rating, typedAnswer)` | `void` | Ghi kết quả học một thẻ theo bảng "Học xong một thẻ thì ghi gì" ở [03 – Database](03-database.md). `typedAnswer` là chữ gõ sai, `null` nếu không gõ hoặc gõ đúng | `StudyScreen.Rate`, màn Gõ đáp án | [#12](https://github.com/VuxSussy/IT008_Project/issues/12) | Chưa có |
| `GetMistakes()` | `List<Flashcard>` | Các từ có `LastRating` là 1 hoặc 2, từ sai nhiều lần lên đầu | Màn Sổ lỗi, `MainWindow` (số trên nút Sổ lỗi) | [#12](https://github.com/VuxSussy/IT008_Project/issues/12) | Chưa có |

### `ProfileStore` (`Data/ProfileStore.cs`)

Số liệu của người đang đăng nhập cho màn Hồ sơ. Lớp này chỉ đọc.

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `GetStudyDays()` | `HashSet<DateTime>` | Mọi ngày có học | `ProfileScreen` | | Đã có |
| `GetChallengeHistory()` | `List<ChallengeResult>` | Các lượt thử thách, mới nhất đứng đầu | `ProfileScreen` | | Đã có |
| `GetRushScores()` | `List<int>` | Điểm các lượt Đua từ, cũ nhất đứng đầu | `ProfileScreen` | | Đã có |

### Lớp chứa dữ liệu

`Flashcard` (`Data/Flashcard.cs`) và `Folder` (`Data/Folder.cs`) chỉ có thuộc tính. Xem danh sách thuộc tính ở [03 – Database](03-database.md). Code tự tính `IsLearned` (`LastRating` từ 3 trở lên) và `Category`, nên hai giá trị này không có cột riêng trong bảng.

## 2. Cửa sổ chính (`MainWindow.cs`)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `ShowScreen(screen)` | `void` | Hiển thị màn trong vùng nội dung và đánh dấu nút tương ứng trên menu | Nút menu, các màn cần chuyển màn: `(FindForm() as MainWindow)?.ShowScreen(...)` | [#3](https://github.com/VuxSussy/IT008_Project/issues/3) | Đã có |
| `OpenSettings()`, `CloseSettings()` | `void` | Mở khung Cài đặt nổi trên nền mờ, đóng lại thì về màn đang mở trước đó | Nút bánh răng, màn Hồ sơ, `SettingsScreen` | | Đã có |
| `SelectMenuButton()` (riêng) | `void` | Tô nút menu đang chọn, tô ngay trước khi dựng màn mới | `ShowScreen` | [#3](https://github.com/VuxSussy/IT008_Project/issues/3) | Đã có |
| `RefreshMistakeBadge()` | `void` | Đếm số từ trong sổ lỗi bằng `StudyStore.GetMistakes()` rồi hiện lên nút Sổ lỗi | `ShowScreen` | [#3](https://github.com/VuxSussy/IT008_Project/issues/3) | Đã có |

`MainWindow` chuyển phím Space tới `StudyScreen.Flip()` và các phím 1–4 tới `StudyScreen.Rate(rating)`. Khi Cài đặt đang mở thì phím Esc đóng Cài đặt.

`ShowOverlay(isShow)` bật, tắt nền mờ; màn nào mở hộp thoại cũng dùng được, như `FolderScreen` gọi qua sự kiện `OverlayRequested`. `RefreshBackdrop()` chụp lại nền khi cửa sổ đổi cỡ hoặc đổi chế độ màu. `ChangeTheme(mode)` đổi sáng, tối cho cả cửa sổ, Cài đặt gọi khi bấm một ô màu.

Chỗ nào thay nhiều thứ cùng lúc (đổi màn, đổi tab, mở Cài đặt) thì đặt trong `using (new PaintPause(khung)) { ... }` để màn hình chỉ đổi một lần, không chớp. Trong khối đó không mở hộp thoại và không dùng thêm `PaintPause` cho cùng một khung.

## 3. Các màn hình (`Screens/`)

Các hàm `public` của màn hình trùng với bảng ở [02 – Quy ước code](02-quy-uoc-code.md), mục 2.

### Tổng quan (`OverviewScreen`)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `ShowNumbers()` (riêng) | `void` | Điền thẻ từ lớn, số từ chưa thuộc, dải bộ từ và ô Sổ lỗi | Khi mở màn | [#8](https://github.com/VuxSussy/IT008_Project/issues/8) | Đã có |
| `PickWordForCard(cards)` (riêng) | `Flashcard` | Chọn từ in trên thẻ lớn. Ưu tiên từ chưa học, mỗi ngày một từ | `ShowNumbers` | [#15](https://github.com/VuxSussy/IT008_Project/issues/15) | Đã có |

`ArrangeFeed()` trong `OverviewScreen.Layout.cs` xếp chỗ các khung theo cỡ cửa sổ; `ShowLessons` và `ShowCalendar` điền khung bài học và lịch ngày học.

### Hồ sơ (`ProfileScreen`)

Khi mở màn, `ShowLearned`, `ShowStudyDays`, `ShowChallenges`, `ShowRush` và `ShowCourses` đọc số liệu rồi điền vào các ô. `ShowTab(tabButton)` đổi giữa hai tab.

### Thư mục (`FolderScreen`)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `LoadFolders()` (riêng) | `void` | Hiển thị danh sách thư mục trong `folderListBox` | Khi mở màn, sau khi tạo, đổi tên, xóa thư mục | [#6](https://github.com/VuxSussy/IT008_Project/issues/6) | Chưa có |
| `LoadWords(folderId)` (riêng) | `void` | Lọc các từ trong thư mục đang chọn theo ô tìm kiếm rồi hiển thị trong `wordGrid` | Chọn thư mục, gõ ô tìm, sau khi thêm, sửa, xóa từ | [#6](https://github.com/VuxSussy/IT008_Project/issues/6) | Chưa có |

Các nút thêm, sửa, xóa thư mục và từ chỉ gọi hàm của `FolderStore`, `FlashcardStore` rồi tải lại ([#11](https://github.com/VuxSussy/IT008_Project/issues/11)). Nút Học thư mục này gọi `StudyScreen.StartFolder(folderId)`. Nút Nhập nhiều từ mở `ImportWordsDialog` ([#16](https://github.com/VuxSussy/IT008_Project/issues/16)).

### Học lật thẻ (`StudyScreen`)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `Flip()` | `void` | Hiện nghĩa, câu ví dụ, mẹo nhớ; bật 4 nút Quên/Khó/Nhớ/Dễ | Nút Lật, phím Space | [#5](https://github.com/VuxSussy/IT008_Project/issues/5) | Có khung |
| `Rate(rating)` | `void` | Gọi `StudyStore.SaveResult(card.Id, rating, null)` rồi sang thẻ tiếp; hết lượt thì gọi `StartRound()` | 4 nút Quên/Khó/Nhớ/Dễ, phím 1–4 | [#9](https://github.com/VuxSussy/IT008_Project/issues/9) | Đã có |
| `StartFolder(folderId)` | `void` | Lấy từ của thư mục (0 là tất cả) rồi bắt đầu vòng 1; thư mục trống thì báo | Nút Học ngay, nút Học thư mục này | [#9](https://github.com/VuxSussy/IT008_Project/issues/9) | Đã có |
| `ShowCard(card)` (riêng) | `void` | Hiện từ và phiên âm, ẩn phần còn lại, làm mờ 4 nút | `StartRound`, `Rate` | [#5](https://github.com/VuxSussy/IT008_Project/issues/5) | Chưa có |
| `StartRound()` (riêng) | `void` | Xáo danh sách, về thẻ đầu, tăng số vòng; thẻ đầu trùng thẻ vừa học thì đổi chỗ với thẻ thứ hai | `StartFolder`, `Rate` | [#9](https://github.com/VuxSussy/IT008_Project/issues/9) | Đã có |
| `Speak(word)` (riêng) | `void` | Đọc từ bằng giọng đọc của Windows, chạy nền để app không đứng | Nút phát âm | [#5](https://github.com/VuxSussy/IT008_Project/issues/5) | Chưa có |

### Gõ đáp án (`TypeAnswerScreen`)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `Start(cards)` | `void` | Bắt đầu luyện gõ với danh sách từ được đưa vào (mặc định là tất cả) | Khi mở màn, nút Luyện lại ở Sổ lỗi | [#10](https://github.com/VuxSussy/IT008_Project/issues/10) | Chưa có |
| `CheckAnswer(typed, answer)` (riêng) | `bool` | Bỏ khoảng trắng hai đầu, so không phân biệt hoa thường | Nút Chấm, phím Enter | [#10](https://github.com/VuxSussy/IT008_Project/issues/10) | Chưa có |
| `ShowDiff(typed, answer)` (riêng) | `void` | Tô cam phần gõ sai ở giữa (giống từ đầu, giống từ cuối, còn lại là chỗ sai) trong `diffPanel` | Khi chấm sai | [#17](https://github.com/VuxSussy/IT008_Project/issues/17) | Chưa có |

### Sổ lỗi (`MistakeScreen`)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `LoadMistakes()` (riêng) | `void` | Lấy danh sách từ `StudyStore.GetMistakes()` rồi hiển thị trong `mistakeGrid` theo bộ lọc đang chọn (Tất cả / Gõ sai / Quên, Khó) | Khi mở màn, bấm nút lọc | [#13](https://github.com/VuxSussy/IT008_Project/issues/13) | Chưa có |

Nút Luyện lại chuyển sang màn Gõ đáp án rồi gọi `TypeAnswerScreen.Start(...)` với các từ trong sổ.

### Ghép cặp (`MatchScreen`, không bắt buộc)

| Hàm | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `NewGame()` (riêng) | `void` | Lấy ngẫu nhiên 6 từ, xáo cột nghĩa, đặt lại giờ và số lần nhầm | Khi mở màn, nút Chơi lại | [#18](https://github.com/VuxSussy/IT008_Project/issues/18) | Chưa có |

## 4. Hộp thoại (`Dialogs/`)

Hộp thoại trả kết quả qua thuộc tính. Màn mở hộp thoại chịu trách nhiệm lưu kết quả (xem [02 – Quy ước code](02-quy-uoc-code.md), mục 3).

| Hàm / thuộc tính | Trả về | Làm gì | Ai gọi | Issue | Tình trạng |
|---|---|---|---|---|---|
| `AddCardDialog(existing)` | | Mở hộp thoại thêm, sửa một từ | Màn Thư mục | [#11](https://github.com/VuxSussy/IT008_Project/issues/11) | Đã có (từ bản chạy thử) |
| `AddCardDialog.Card` | `Flashcard?` | Từ người dùng vừa nhập, đọc sau khi bấm Lưu | Màn Thư mục | [#11](https://github.com/VuxSussy/IT008_Project/issues/11) | Đã có |
| `ImportWordsDialog(folderId)` | | Mở hộp thoại nhập nhiều từ vào một thư mục | Màn Thư mục, nút Nhập nhiều từ | [#16](https://github.com/VuxSussy/IT008_Project/issues/16) | Chưa có |
| `ParseLines(text)` (riêng) | `void` | Tách từng dòng `từ - nghĩa` bằng `Split(" - ")`, hiện dòng đúng và dòng lỗi vào `previewListBox`, cập nhật `summaryLabel` | Khi gõ hoặc dán vào `inputTextBox` | [#16](https://github.com/VuxSussy/IT008_Project/issues/16) | Chưa có |

Khi bấm Thêm trong `ImportWordsDialog`, app gọi `FlashcardStore.Add` cho từng dòng hợp lệ và dùng `Exists` để bỏ qua từ đã có. Xem [#16](https://github.com/VuxSussy/IT008_Project/issues/16).
