# Kiểm thử học và thi đua ngày 22/12/2026

## Môi trường và phạm vi

Bản thử dùng .NET SDK 10.0.401, WinForms và SQL Server cục bộ với Windows Authentication. Chương trình kiểm thử chạy trong bản sao riêng, gọi các màn hình và lớp dữ liệu của ứng dụng, dùng cơ sở dữ liệu mới cho từng nhóm thử. Tên máy chủ và cơ sở dữ liệu chỉ thay đổi trong bản sao. Nhánh nộp dùng cấu hình mặc định của nhóm.

## Kết quả quan sát

| Thao tác | Kết quả |
| --- | --- |
| Học 3 vòng với 10 thẻ, lần lượt dùng các mức 1–4 | Mỗi vòng đủ 10 mã thẻ riêng biệt. Thẻ đầu vòng sau khác thẻ cuối vòng trước. Mở lại tiến trình vẫn đọc đúng 10 mức đã lưu. |
| Đổi từ lan sang minh | Hai tài khoản có tiến độ riêng trên cùng bộ thẻ. |
| Để trống, thử curious, thêm khoảng trắng và đổi chữ hoa, sau đó nhập curios | Ô trống vẫn cho nhập và không thêm lỗi. Hai cách viết đúng đều được chấp nhận. Chữ u bị thiếu có viền cam. |
| Tạo 2 lỗi gõ, lọc Quên / Khó rồi lọc Gõ sai và luyện lại | Bộ lọc trống tắt nút luyện. Gõ đúng cả hai từ đưa số lỗi về 0. |
| Đua từ, trả lời đúng 22 lần, bỏ trống một lần và sai hai lần | Hết mạng, ghi kỷ lục 22, đứng trên minh 21. Đọc lại kỷ lục được sau khi mở lại. Danh sách mã thẻ lỗi và số lần sai giữ nguyên. |
| Để yên một lượt đủ 180 giây | [Tự kết thúc khi hết giờ](assets/learning/time.png). |
| Admin đặt Giáng sinh hôm nay, đăng ký tài khoản mới, làm bài, sau đó trả về Tự chọn | Đủ 14 dòng lịch. Cả 10 từ thuộc Giáng sinh, [kết quả 10/10](assets/learning/challenge.png). Đọc lại lịch thấy mã thư mục hôm nay trống. |

## Kiểm tra chéo cho #23

- Tạo hai thư mục, đổi tên, nhập năm dòng hợp lệ kèm một dòng sai định dạng và một dòng trùng. Có đúng năm từ được thêm. Sửa một từ, xóa một từ và xóa thư mục. Từ đã sửa chuyển về thư mục mặc định.
- Ghép nhầm một lần rồi ghép đúng cả sáu cặp. Màn hình ghi nhận hoàn thành và đúng một lần nhầm.
- Tạo khóa học và gắn một bài học. Khi chuyển thư mục của bài sang theo mùa, bài biến mất khỏi khóa học và có trong danh sách theo mùa.
- Đã mở các màn Thư mục, Khóa học, Ghép cặp, Thử thách và Tổng quan. Nhóm cần đối chiếu các lượt thử chéo còn lại trên bản main sau khi ghép.

## Phần còn lại của #20

Máy thử đã có SQL Server. Chưa có ảnh cài SQL Server Express và SSMS trên máy Windows mới. Khi kiểm tra bản cuối, thực hiện [hướng dẫn cài đặt](01-bat-dau.md), lưu ảnh từng bước, xác nhận giọng đọc tiếng Anh và mở bản main bằng F5. Kiểm tra cơ sở dữ liệu tự tạo theo tên trong Database.cs là `Flashcards`. Thử lại các luồng Admin, lan và đăng ký mới theo [issue #20](https://github.com/VuxSussy/IT008_Project/issues/20), sau đó chuyển ảnh cho phần hướng dẫn #22.

## Kiểm tra bổ sung trên main 77a498d và bản sửa #75

- Bài 2 mở cho lan và còn khóa với minh. Sau khi lan nhớ 8/10 từ bài 2, bài 3 mở cho lan. Tìm theo nghĩa “tò mò” ra curious và nút học mở đúng thư mục.
- Kiểm tra tên trùng, mật khẩu ngắn, thư mục mặc định sau đăng ký và thư mục riêng giữa hai người. Nhập năm dòng, sai dòng thứ ba, giao diện báo đúng dòng và thêm bốn từ.
- Khi lịch bắt đầu từ ngày mai, lan chưa thấy thư mục. Đặt từ hôm nay thì thư mục xuất hiện. Sau khi gỡ lịch, bản 77a498d ẩn cả từ đã sai. Bản sửa #75 vẫn ẩn thư mục và [giữ từ Christmas trong Sổ lỗi của lan](assets/learning/season.png). Minh không thấy lỗi của lan. Ghi mức Nhớ thì từ ra khỏi sổ.
