# Học từ vựng và thi đua

## Học theo vòng

Người học chọn một thư mục hoặc tất cả các từ có thể truy cập. Ứng dụng lấy danh sách thẻ một lần khi bắt đầu, sau đó dùng `Random.Shared.Shuffle` để xáo thứ tự. Chỉ số thẻ tăng sau mỗi lần đánh giá nên một vòng đi qua mỗi thẻ đúng một lần. Khi sang vòng mới, ứng dụng so sánh mã thẻ đầu với mã thẻ vừa học. Nếu trùng và có từ hai thẻ trở lên, ứng dụng đổi chỗ hai thẻ đầu. Với thư mục chỉ có một từ, thẻ đó xuất hiện ở mọi vòng.

Bốn mức Quên, Khó, Nhớ và Dễ tương ứng với các giá trị từ 1 đến 4. Mỗi lần đánh giá, ứng dụng cập nhật bảng `CardProgress` theo cặp mã người dùng và mã thẻ. Nhờ vậy, Lan và Minh cùng học một bộ từ nhưng có thể có mức nhớ khác nhau.

![Vòng đầu của bài gồm mười thẻ](assets/learning/study.png)

## Gõ đáp án và luyện lại

Ứng dụng bỏ khoảng trắng ở hai đầu và so sánh không phân biệt chữ hoa, chữ thường. Ví dụ, ` Curious` được chấp nhận cho `curious`. Ô trống chỉ hiện lời nhắc. Gõ đúng ghi mức Nhớ, gõ sai ghi mức Quên và lưu nội dung đã nhập.

Để chỉ vị trí cần sửa, ứng dụng tìm phần giống nhau từ đầu và từ cuối, tránh đếm trùng. Với đáp án `curious` và câu trả lời `curios`, hai phần trùng là `curio` và `s`. Chữ **u** nằm giữa được viền cam. Nếu người học gõ thừa, dấu trừ đánh dấu vị trí cần bỏ. Cách so sánh này khoanh một đoạn giữa hai phần khớp, nên nhiều lỗi tách rời có thể nằm chung trong một đoạn.

![Chữ u bị thiếu](assets/learning/diff.png)

Sổ lỗi liệt kê các thẻ có mức gần nhất là Quên hoặc Khó, ưu tiên thẻ có nhiều lần sai. Bộ lọc Gõ sai chọn các thẻ còn lưu đáp án sai. Bộ lọc Quên / Khó chọn phần còn lại. Nút Luyện lại đưa đúng danh sách đang xem sang màn Gõ đáp án. Gõ đúng hoặc chọn Nhớ, Dễ khi học lật thẻ sẽ đưa thẻ ra khỏi sổ.

![Hai từ cần luyện lại](assets/learning/book.png)

## Thử thách hằng ngày

Quản trị viên có thể chọn thư mục cho 14 ngày kể từ hôm nay. Với ngày Tự chọn, ứng dụng lấy từ trong các bài học và thư mục theo mùa đang diễn ra. Khi đã chọn thư mục, ứng dụng chỉ lấy từ của thư mục đó.

Ứng dụng sắp xếp thẻ theo mã rồi xáo bằng bộ sinh số giả ngẫu nhiên có giá trị khởi tạo là ngày theo dạng yyyyMMdd. Khi nguồn từ và phiên bản ứng dụng giống nhau, mọi người nhận cùng thứ tự mà không cần lưu sẵn một bộ đề riêng cho từng ngày. Ứng dụng lấy tối đa 10 thẻ, yêu cầu ít nhất 5 thẻ. Nếu thay đổi nguồn từ trong ngày, người bắt đầu sau có thể nhận bộ đề khác. Khi người chơi bắt đầu, bảng `ChallengeAnswers` lưu chi tiết lượt làm để xem lại.

![Đặt thử thách Giáng sinh](assets/learning/schedule.png)

## Đua từ

Mỗi lượt kéo dài tối đa ba phút. Người chơi cần tối thiểu 10 từ và có ba mạng. Gõ đúng được một điểm và chuyển từ ngay. Gõ sai hoặc bỏ trống mất một mạng. Nếu còn mạng, đáp án hiện trong một giây. Hết thời gian hoặc mất mạng cuối cùng thì lượt chơi kết thúc.

Ứng dụng lưu điểm vào `RushResults` và ghi ngày hoạt động. Bảng xếp hạng lấy điểm cao nhất của từng người chơi, loại tài khoản quản trị và cho các điểm bằng nhau cùng hạng. Đua từ đo tốc độ phản xạ nên kết quả không thay đổi mức nhớ hoặc thêm từ vào Sổ lỗi.

![Kỷ lục mới sau khi hết mạng](assets/learning/end.png)

## Chuỗi ngày và tiến độ khóa học

Bảng `StudyDays` ghi tối đa một dòng cho một người trong một ngày. Ứng dụng đếm lùi từ hôm nay, hoặc từ hôm qua nếu hôm nay chưa học, và dừng ở ngày đầu tiên bị gián đoạn.

Bài đầu luôn mở. Người học mở bài kế tiếp khi đã mở bài trước và đạt ít nhất 80% số từ ở mức Nhớ hoặc Dễ. Ví dụ, với bài có 10 từ, 7 từ đã nhớ chưa đủ, 8 từ đã nhớ thì đủ. Bài trống được tính là hoàn thành. Quản trị viên có thể xem mọi bài.
