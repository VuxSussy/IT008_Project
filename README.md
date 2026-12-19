# Flashcards – Đồ án IT008

Flashcards là ứng dụng học từ vựng tiếng Anh bằng thẻ lật, viết bằng C# WinForms (.NET 10).

| Thành viên | Vai trò |
|---|---|
| Võ Lê Anh Vũ | Trưởng nhóm - Tech Lead |
| Võ Việt Tường | Thành viên |
| Nguyễn Trần Tuấn Anh | Thành viên |
| Bùi Nhật Tuấn | Thành viên |

## Chạy app

1. Cài các công cụ trong hướng dẫn [Bắt đầu](docs/01-bat-dau.md).
2. Tải mã nguồn bằng lệnh `git clone https://github.com/VuxSussy/IT008_Project.git`.
3. Mở `FlashcardsApp.slnx` trong Visual Studio rồi bấm **F5** để chạy.

## Tài liệu

| Tài liệu | Khi nào cần đọc |
|---|---|
| [01 – Bắt đầu](docs/01-bat-dau.md) | Khi mới tham gia nhóm và cần cài công cụ, chạy app hoặc làm quen với Git |
| [02 – Quy ước code](docs/02-quy-uoc-code.md) | Trước khi viết code |
| [03 – Database](docs/03-database.md) | Khi cần xem cấu trúc bảng hoặc viết phần đọc, ghi dữ liệu |
| [04 – Giao diện](docs/04-gui.md) | Khi cần xem bản thiết kế và các bước kiểm tra của từng màn |
| [05 – Danh sách hàm](docs/05-danh-sach-ham.md) | Khi cần tra một hàm, xem ai gọi hoặc tìm issue liên quan |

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

