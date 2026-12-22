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
