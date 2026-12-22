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
│   ├── MainWindow.cs               cửa sổ chính: menu trái 3 nhóm, ô tài khoản, nút Cài đặt, chỗ hiện màn hình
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
│   │   ├── Profile/                Hồ sơ: số liệu học, lịch ngày học, lịch sử thử thách
│   │   ├── Settings/               Cài đặt: tài khoản, chế độ màu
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
│   ├── Fonts/                      font Inter đi kèm app
│   ├── Assets/                     biểu tượng app: app.ico và hai file .svg gốc
│   ├── Controls/                   control vẽ riêng, dùng chung
│   │   ├── StudyTheme.cs           màu dùng chung, hàm bo góc
│   │   ├── StudyTheme.Fonts.cs     font chữ dùng chung
│   │   ├── StudyTheme.Native.cs    thanh tiêu đề, thanh cuộn, ô nhập theo chế độ sáng, tối
│   │   ├── StudyTheme.AppIcon.cs   biểu tượng trên thanh tiêu đề và thanh tác vụ
│   │   ├── StudyTheme.Scaling.cs   phóng dòng, cột, lề của bảng theo màn đang dùng
│   │   ├── Icons.cs                vẽ biểu tượng
│   │   ├── StudyButton.cs          nút bo góc
│   │   ├── CardPanel.cs            khung trắng bo góc
│   │   ├── DimPanel.cs             nền mờ phía sau Cài đặt và hộp thoại
│   │   ├── PageLayout.cs           xếp cột giữa của các màn theo cỡ cửa sổ
│   │   ├── PaintPause.cs           giữ hình cũ trong lúc đổi màn, để không bị chớp
│   │   ├── InputPanel.cs           khung bo góc quanh ô nhập, viền xanh khi đang gõ
│   │   ├── ClickableControl.cs     phần chung của các control tự vẽ bấm được
│   │   ├── ActivityCard.cs         ô hoạt động ở màn Tổng quan: hình, tên, nút
│   │   ├── ActivityPicture.cs      ba kiểu hình của ActivityCard
│   │   ├── HomeRow.cs              một dòng bấm được ở màn Tổng quan
│   │   ├── WordCard.cs             thẻ từ lớn ở màn Tổng quan, bấm để xem nghĩa
│   │   ├── DeckStrip.cs            dải vạch cho thấy cả bộ từ đã nhớ tới đâu
│   │   ├── StatCard.cs             ô số liệu ở màn Hồ sơ
│   │   ├── StudyCalendar.cs        lịch các ngày có học ở Tổng quan và Hồ sơ
│   │   ├── ThemeOption.cs          ô chọn chế độ màu ở màn Cài đặt
│   │   ├── ProgressRing.cs         vòng tròn tiến độ
│   │   ├── ChipLabel.cs            biểu tượng kèm chữ (chuỗi ngày, điểm)
│   │   ├── AccountButton.cs        ô tài khoản cuối menu, bấm để mở Hồ sơ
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
│       ├── RushStore.cs            đua từ
│       └── ProfileStore.cs         số liệu cho màn Hồ sơ, chỉ đọc
├── docs/                           tài liệu, đọc theo số thứ tự
│   └── assets/                     ảnh minh họa màn hình
├── scripts/                        kiểm tra máy trước khi làm
│   ├── setup-windows.ps1
│   └── setup-mac.sh
└── .github/                        mẫu pull request, người duyệt code
```
