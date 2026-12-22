# Bắt đầu với FlashcardsApp

## Cài công cụ và chạy ứng dụng

Xem [ảnh từng bước cài SQL Server Express, Visual Studio và SSMS](08-cai-dat-may-moi.md) trên máy Windows mới.

1. Cài [**Git**](https://git-scm.com/download/win).
2. Cài [**Visual Studio 2026 Community**](https://visualstudio.microsoft.com/) và chọn **.NET desktop development** trong bộ cài.
3. Cài **SQL Server 2022 Express**, chọn **Basic**. Cài thêm **SQL Server Management Studio** để xem dữ liệu. Lần đầu mở, app sẽ tự tạo cơ sở dữ liệu `Flashcards` (xem [03 – Database](03-database.md)).
4. Gửi tên tài khoản GitHub cho trưởng nhóm để được thêm vào nhóm. Sau đó, chạy các lệnh sau để cấu hình Git và tải repo.

```bash
git config --global user.name "your-github-name"
git config --global user.email "your-email@example.com"
git clone https://github.com/VuxSussy/IT008_Project.git
```

5. Mở `FlashcardsApp.slnx` trong Visual Studio và bấm **F5**. Nếu cửa sổ ứng dụng mở lên, bạn đã chạy được app.

| Lỗi | Cách sửa |
|---|---|
| Không mở được `.slnx` | Trong Visual Studio Installer, chọn **Modify** rồi chọn **.NET desktop development** |
| Form không mở trong Designer | Đóng Visual Studio, mở lại `FlashcardsApp.slnx` |
| Nút phát âm bị mờ hoặc đọc bằng giọng lạ | Vào **Settings → Time & language → Speech → Add voices → English (United States)** để cài giọng tiếng Anh. Bạn cần mạng để tải giọng đọc. Sau khi tải xong, app có thể phát âm khi ngoại tuyến |

## Chạy app với dữ liệu mẫu

1. Chạy `git switch main` rồi `git pull` để lấy code mới nhất.
2. Bấm **F5** trong Visual Studio. Lần đầu mở, app tự tạo cơ sở dữ liệu `Flashcards`, 3 tài khoản mẫu (`admin`, `lan`, `minh`, mật khẩu `123456`) và 50 thẻ mẫu (30 thẻ trong 3 bài học, 10 thẻ Giáng sinh và 10 thẻ Tết).

## Làm việc trên macOS

WinForms và Designer chỉ chạy trên Windows. Nếu dùng macOS, bạn có thể sửa code và tài liệu bằng VS Code.

- Mở thư mục repo bằng VS Code, bấm **Install** khi VS Code gợi ý cài tiện ích (EditorConfig, C# Dev Kit).
- Giữ nguyên `git config core.autocrlf`. Repo đã dùng `.gitattributes` để thống nhất cách xuống dòng giữa các máy.
- Chỉnh giao diện trên Windows. Khi làm trên macOS, đừng sửa các file `.Designer.cs`.

## Làm việc theo issue

Ví dụ dưới đây dùng issue **05 · FolderScreen: hiện thư mục và bảng từ**.

```bash
git switch main
git pull                                   # lấy code mới nhất
git switch -c vu/05-folder-screen          # nhánh riêng: tên/"số issue"-"mô tả"
git status                                 # xem đã sửa file nào
git add FlashcardsApp/Screens/Folder/
git commit -m "Hiện danh sách thư mục và bảng từ trong FolderScreen" # mô tả bằng tiếng việt và sử dụng tiếng ạnh cho những từ chuyên ngành hoặc dịch ra tiếng việt sẽ khó hiểu
git push -u origin vu/05-folder-screen
```

Trên GitHub, bấm **Compare & pull request** và ghi `Closes #5` trong phần mô tả. Dùng số issue hiển thị cạnh tên thẻ trên GitHub. Nếu cần review, nhắn nhóm. Tech Lead là người duyệt mặc định. Khi PR đã ổn, bấm **Merge pull request** rồi kéo thẻ sang cột **Done** trên Project.

## Hai quy tắc khi dùng Git

- Không đẩy thẳng lên `main`.
- Không `git add .` khi chưa xem `git status`.

