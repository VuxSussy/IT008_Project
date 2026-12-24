# Flashcards – Đồ án IT008

Flashcards là ứng dụng học từ vựng tiếng Anh bằng thẻ lật, viết bằng C# WinForms (.NET 10).

## 1. Thành viên

| Thành viên | Vai trò |
|---|---|
| Võ Lê Anh Vũ | Trưởng nhóm - Tech Lead |
| Võ Việt Tường | Thành viên |
| Nguyễn Trần Tuấn Anh | Thành viên |
| Bùi Nhật Tuấn | Thành viên |

## 2. Giới thiệu ứng dụng

Flashcards là ứng dụng học và ôn tập từ vựng tiếng Anh trên Windows. Ứng dụng hỗ trợ người học tự xây dựng bộ từ, luyện tập theo nhiều hình thức và theo dõi tiến độ học tập. Người quản trị có thể quản lý tài khoản, khóa học và nội dung thử thách.

**Các chức năng chính:**

- Quản lý khóa học, thư mục và thẻ từ vựng.
- Học bằng thẻ lật, gõ đáp án, ghép cặp và ôn tập từ đã trả lời sai.
- Thử thách hằng ngày, Đua từ và bảng xếp hạng.
- Thống kê tiến độ học tập và quản trị người dùng.

**Công nghệ:** C#, Windows Forms (.NET 10), Microsoft SQL Server Express.

## 3. Hướng dẫn cài đặt và chạy

### Bước 1. Chuẩn bị môi trường

Trên máy Windows, cài đặt:

- [Visual Studio 2026 Community](https://visualstudio.microsoft.com/) — chọn workload **.NET desktop development** và .NET 10 SDK.
- [SQL Server 2022 Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) — chọn **Basic**, sử dụng instance mặc định `SQLEXPRESS`.
- [Git](https://git-scm.com/download/win) — chỉ cần nếu tải mã nguồn bằng lệnh Git.

SQL Server Management Studio (SSMS) là công cụ tùy chọn để quản lý cơ sở dữ liệu, không bắt buộc để chạy ứng dụng.

### Bước 2. Tải mã nguồn

Mã nguồn: https://github.com/VuxSussy/IT008_Project

Có thể chọn **Code → Download ZIP** rồi giải nén, hoặc sử dụng Git:

```powershell
git clone https://github.com/VuxSussy/IT008_Project.git
cd IT008_Project
```

Nếu đã có thư mục mã nguồn trong gói nộp đồ án, có thể bỏ qua bước tải xuống.

### Bước 3. Khởi chạy

1. Kiểm tra dịch vụ **SQL Server (SQLEXPRESS)** đang chạy.
2. Mở file `FlashcardsApp.slnx` bằng Visual Studio.
3. Chờ Visual Studio khôi phục các gói NuGet.
4. Nhấn **F5** để chạy ứng dụng.

Trong lần chạy đầu tiên, ứng dụng tự tạo cơ sở dữ liệu `Flashcards` và dữ liệu mẫu. Không cần chạy thủ công một file SQL khi cài đặt đúng instance.

> Nếu không kết nối được cơ sở dữ liệu, kiểm tra tên instance `.\SQLEXPRESS` và trạng thái dịch vụ SQL Server.

### Bước 4. Đăng nhập thử

Các tài khoản mẫu được tạo khi khởi tạo cơ sở dữ liệu mới:

| Tên đăng nhập | Mật khẩu mẫu | Vai trò |
| --- | --- | --- |
| lan | 123456 | Người học |
| minh | 123456 | Người học |
| admin | admin123 | Quản trị viên |

Các tài khoản này dành cho mục đích kiểm thử đồ án. Nếu sử dụng cơ sở dữ liệu đã có, mật khẩu có thể đã được thay đổi.


## Thư mục

```
IT008_Project/
├── FlashcardsApp.slnx              mở file này bằng Visual Studio
├── FlashcardsApp/                  code của app
│   ├── Program.cs                  điểm bắt đầu: tạo dữ liệu, đăng nhập, mở MainWindow
│   ├── MainWindow.cs               cửa sổ chính: menu trái 3 nhóm, ô tài khoản, chỗ hiện màn hình
│   ├── MainWindow.Designer.cs
│   ├── Screens/                    mỗi màn một thư mục
│   │   ├── Overview/               Tổng quan
│   │   ├── Course/                 Khóa học
│   │   ├── Folder/                 Thư mục của tôi
│   │   ├── Study/                  Học lật thẻ
│   │   ├── TypeAnswer/             Gõ đáp án
│   │   ├── Mistake/                Sổ lỗi
│   │   ├── Challenge/              Thử thách hằng ngày
│   │   ├── Rush/                   Đua từ
│   │   ├── Leaderboard/            Bảng xếp hạng
│   │   ├── Match/                  Ghép cặp (tùy chọn)
│   │   └── Admin/                  Quản trị, chỉ Admin thấy
│   │       ├── AdminScreen.cs          khung 4 tab
│   │       ├── AdminCoursePanel.cs     tab Khóa học
│   │       ├── AdminSeasonPanel.cs     tab Theo mùa
│   │       ├── AdminChallengePanel.cs  tab Thử thách
│   │       └── AdminUserPanel.cs       tab Người dùng
│   ├── Dialogs/                    hộp thoại
│   │   ├── LoginDialog.cs          đăng nhập, đăng ký
│   │   ├── AddCardDialog.cs        thêm, sửa từ
│   │   └── ImportWordsDialog.cs    nhập nhiều từ (chưa có, #16)
│   ├── Controls/                   control vẽ riêng, dùng chung
│   │   ├── StudyTheme.cs           màu dùng chung, hàm bo góc
│   │   ├── Icons.cs                vẽ biểu tượng
│   │   ├── StudyButton.cs          nút bo góc
│   │   ├── CardPanel.cs            khung trắng bo góc
│   │   ├── HomeRow.cs              một dòng bấm được ở màn Tổng quan
│   │   ├── ProgressRing.cs         vòng tròn tiến độ
│   │   ├── ChipLabel.cs            viên bo tròn có biểu tượng (chuỗi ngày, điểm)
│   │   ├── AvatarBox.cs            hình tròn có chữ cái đầu của tên
│   │   └── LogoBox.cs, SpacedLabel.cs, StatusLabel.cs
│   └── Data/                       lớp dữ liệu và mọi câu SQL
│       ├── Database.cs             tạo bảng và dữ liệu mẫu
│       ├── Session.cs              người đang đăng nhập
│       ├── User.cs, Flashcard.cs, Folder.cs, Course.cs, Lesson.cs
│       ├── RankRow.cs, ChallengeResult.cs, ChallengeDay.cs, UserSummary.cs
│       ├── UserStore.cs            tài khoản
│       ├── FlashcardStore.cs       từ vựng
│       ├── FolderStore.cs          thư mục, thư mục theo mùa
│       ├── StudyStore.cs           kết quả học, sổ lỗi
│       ├── ActivityStore.cs        ngày học, chuỗi ngày
│       ├── CourseStore.cs          khóa học và bài
│       ├── ChallengeStore.cs       thử thách hằng ngày
│       └── RushStore.cs            đua từ
├── docs/                           tài liệu, đọc theo số thứ tự
│   └── assets/                     ảnh minh họa màn hình
├── scripts/                        kiểm tra máy trước khi làm
│   ├── setup-windows.ps1
│   └── setup-mac.sh
└── .github/                        mẫu pull request, người duyệt code
```

