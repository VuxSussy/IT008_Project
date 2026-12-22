# Cài Flashcards trên máy mới

Bản thử dùng mã nguồn [4d4f3d5](https://github.com/VuxSussy/IT008_Project/commit/4d4f3d5be6498d8f7a14992285bfa4f73230d2b7) trên Windows Server 2022 Standard Evaluation có giao diện Desktop Experience. Máy ảo VMware có 4 CPU ảo, 8 GB RAM và ổ đĩa 85 GB. Các đường dẫn dưới đây nằm trong máy ảo.

## 1. Cài SQL Server 2022 Express

1. Tải [SQL Server 2022 Express của Microsoft](https://www.microsoft.com/en-us/download/details.aspx?id=108838). Chạy SQL2022-SSEI-Expr.exe và chọn **Basic** để dùng cấu hình mặc định.

   ![Chọn Basic](assets/setup/sql-basic.png)

2. Đọc điều khoản của Microsoft và chọn **Accept** nếu đồng ý.

   ![Bước xác nhận điều khoản](assets/setup/sql-terms.png)

3. Giữ thư mục cài đặt mặc định và chọn **Install**.

   ![Thư mục cài](assets/setup/sql-location.png)

4. Chờ trình cài tải gói và cấu hình dịch vụ. Giữ kết nối Internet đến khi hoàn thành.

   ![Tải gói SQL Server](assets/setup/sql-download.png)
   ![Cài dịch vụ SQL Server](assets/setup/sql-engine.png)

5. Khi xuất hiện thông báo thành công, kiểm tra **Instance name** là `SQLEXPRESS`. Đây là tên mà ứng dụng dùng trong `Data/Database.cs`.

   ![SQL Server Express cài thành công](assets/setup/sql-success.png)

## 2. Cài Visual Studio

Mở Visual Studio Community 2026 Installer, chọn **.NET desktop development** trong thẻ Workloads rồi bấm **Install**. Bộ công cụ này cần cho dự án WinForms dùng .NET 10. Chờ cài đặt hoàn tất và đóng cửa sổ Visual Studio Installer trước khi chạy bộ cài SSMS vì cả hai dùng chung trình cài.

![Thành phần .NET desktop development](assets/setup/vs-workload.png)

![Visual Studio đã cài thành công](assets/setup/vs-success.png)

## 3. Cài SQL Server Management Studio

Mở bộ cài SSMS 22, chọn **Continue**. Ở màn hình Workloads, giữ các thành phần mặc định và chọn **Install**. Khi SSMS đang cài, nếu Visual Studio báo “Cannot run when setup is in progress”, hãy chờ trình cài kết thúc rồi mở lại solution.

![Thành phần SSMS 22](assets/setup/ssms-options.png)

![Visual Studio Community 2026 và SSMS 22 đã cài xong](assets/setup/ssms-success.png)

## 4. Chạy lần đầu và kiểm tra dữ liệu

1. Lấy bản mới nhất của `main` theo [hướng dẫn bắt đầu](01-bat-dau.md). Trong lần thử trên máy ảo, mã nguồn được chuyển dưới dạng ZIP xuất từ Git và giải nén vào `C:\IT008`.
2. Mở `FlashcardsApp.slnx`. Nếu Visual Studio hỏi tài khoản ở lần mở đầu tiên, có thể chọn **Skip and add accounts later**. Chờ khôi phục các gói NuGet rồi bấm **F5**.
3. Ứng dụng gọi [Database.EnsureCreated](../FlashcardsApp/Data/Database.cs) trước khi mở màn hình đăng nhập. Để kiểm tra lần tạo dữ liệu đầu tiên, giữ nguyên cấu hình và để ứng dụng tự tạo cơ sở dữ liệu.
4. Trong SSMS, kết nối tới `localhost\SQLEXPRESS` bằng **Windows Authentication** với cùng tài khoản Windows đã chạy ứng dụng. Trong Object Explorer, bấm chuột phải vào **Databases**, chọn **Refresh**. Tên cần tìm là `Flashcards`. Issue #20 ghi `FlashcardsDb` nhưng mã nguồn và [tài liệu dữ liệu](03-database.md) dùng `Flashcards`.
5. Trước khi thêm tài khoản hoặc từ mới, mở **New Query** và kiểm tra dữ liệu mẫu bằng truy vấn chỉ đọc sau.

```sql
USE [Flashcards];
SELECT Username, Role FROM dbo.Users ORDER BY Username;
SELECT COUNT(*) AS SoThe FROM dbo.Flashcards;
```

Đối chiếu danh sách với ba tài khoản mẫu `admin`, `lan`, `minh`. Đóng và mở lại ứng dụng để kiểm tra dữ liệu đã lưu còn nguyên.

## 5. Kiểm tra giọng đọc

Trong màn Học, chọn một thẻ và bấm nút phát âm. Nếu nút bị mờ hoặc máy thiếu giọng tiếng Anh, trên Windows 11 mở **Settings → Time & language → Speech → Add voices**, chọn **English (United States)**. Chờ tải xong rồi mở lại ứng dụng và nghe thử. Khi dùng máy ảo, kiểm tra thêm thiết bị âm thanh của máy khách.

Trên Windows Server, nếu máy đã có giọng tiếng Anh nhưng vẫn [báo lỗi phát âm](assets/setup/audio-error.png), mở **Services → Windows Audio**. Nếu trạng thái là **Stopped**, chọn **Start**, đặt **Startup type** thành **Automatic** rồi bấm **OK**. Mở lại ứng dụng và thử phát âm. Trong lần kiểm thử này, dịch vụ ban đầu ở chế độ Manual và chưa chạy.

![Windows Audio đã chạy trên máy ảo](assets/setup/audio-service.png)

## 6. Kết quả kiểm thử ngày 22/12/2026

Bản gốc trên máy ảo được chạy bằng F5 hai lần, đều mở được [màn đăng nhập](assets/setup/first-f5.png). Trước lần chạy đầu chưa tạo cơ sở dữ liệu thủ công. Sau lần chạy đầu, truy vấn trực tiếp bằng SqlClient trên `.\SQLEXPRESS` ghi nhận `Flashcards` có 3 tài khoản và 50 thẻ, gồm 30 thẻ bài học và 20 thẻ theo mùa. Truy vấn trong SSMS ở mục 4 dành cho người cài muốn kiểm tra lại.

Các bước bên dưới dùng bản sao cùng commit trên máy ảo, thay điểm vào chương trình bằng mã kiểm thử gọi các màn WinForms và lớp dữ liệu trên chính cơ sở dữ liệu vừa tạo. Đăng nhập và đăng ký gọi qua UserStore. Việc tạo khóa học và đặt mùa gọi qua CourseStore và FolderStore. Các ảnh ghi lại giao diện trong lúc chạy tự động. Điểm và thời gian trả lời dùng để kiểm tra lưu dữ liệu.

| Bước | Kết quả và ảnh |
| --- | --- |
| Quản trị | Tạo khóa học Review, đặt mùa Giáng sinh từ ngày thử đến ba ngày sau. Chọn Giáng sinh trong [lịch thử thách hôm nay](assets/setup/admin-schedule.png) và lưu thành công. |
| Học với lan | Mở [Khóa học](assets/setup/lan-courses.png), [lật thẻ](assets/setup/lan-flip.png) và thử phát âm. Gõ sai Christmas, thấy từ này trong [Sổ lỗi](assets/setup/lan-errors.png). |
| Thi đua với lan | [Thử thách đạt 10/10](assets/setup/lan-challenge.png). [Đua từ đạt 22 điểm](assets/setup/lan-rush.png), đứng trên minh với 21 điểm trong [bảng xếp hạng](assets/setup/lan-rank.png). |
| Tài khoản mới | Đăng ký review094843, đăng nhập và [hoàn thành thử thách 10/10](assets/setup/registered-challenge.png) độc lập với lan. |
| Khởi động lại | Tiến trình kiểm thử mới đọc được 4 tài khoản, 50 thẻ, khóa học đã tạo, lỗi Christmas và cả hai điểm của lan. Sau khi bật Windows Audio, hai lần thử nút phát âm đều đưa luồng đọc vào trạng thái đang phát trên Speakers với giọng Microsoft David Desktop (English, United States), mã kết quả 0. Chưa đánh giá âm thanh bằng tai. |

![Kết quả kiểm tra dữ liệu sau khi mở lại và trạng thái giọng đọc](assets/setup/restart-audio.png)
