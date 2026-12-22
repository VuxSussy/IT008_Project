# Thiết kế giao diện (có thể thay đổi trong quá trình làm)


`Controls/StudyTheme.cs` đã có bảng màu dùng chung. Dùng xanh `#0F766E` làm màu chính, `#E3F5F1` cho mục đang chọn, cam `#C2410C` cho lỗi, `#F7F9FA` cho nền màn và thẻ trắng bo góc. Với các màn mới, dùng xanh đậm `#13544E` cho dải sự kiện, vàng `#B7791F` trên nền `#FFF7E0` cho chuỗi ngày và kỷ lục, xanh dương `#1E3A8A` trên nền `#E3E9FB` cho bảng xếp hạng.

Ảnh màn 0, 1, 13 và 14 chụp từ app. Ảnh các màn còn lại là bản thiết kế ban đầu, còn menu và cách xếp cũ; chỗ nào ảnh khác chữ thì theo phần chữ. Khi kéo thả control, đặt tên theo bảng của từng màn.

**Cách xếp chung.** Màn luyện tập (Học, Gõ đáp án, Thử thách) dùng một cột rộng 790 ở giữa; cửa sổ cao thì cả cột hạ xuống gần giữa (`PageLayout.CenterVertically`). Hồ sơ và Bảng xếp hạng có cột giữa rộng từ 790 tới 1100 tùy cửa sổ (`PageLayout.ColumnWidth`). Tổng quan rộng theo cửa sổ, tối đa 1840. Cửa sổ to thì hiện thêm khung, chữ gần như giữ nguyên cỡ. Màn quản lý (Khóa học, Thư mục, Quản trị) trải hết chiều ngang. Tiêu đề cỡ 20 đậm nằm góc trên bên trái, tab hoặc nút chính nằm cùng hàng ở bên phải. Mỗi màn chỉ có một nút nền xanh. Ô nhập đặt trong `InputPanel` để có khung bo góc và viền xanh khi đang gõ.

---

## 0. Cửa sổ chính · `MainWindow`

![Cửa sổ chính](assets/gui/0-main-window-app.png)

Cột menu bên trái của cửa sổ chính rộng 240. Phần còn lại hiển thị màn đang chọn. Khi mở app, màn đầu tiên là Tổng quan.

| Tên | Loại | Làm gì |
|---|---|---|
| `brandLabel`, `taglineLabel` | Label | "FLASHCARDS" và "Học từng chút, nhớ thật lâu." |
| `menuPanel`, `menuLayout` | Panel Dock Left rộng 240, TableLayoutPanel | Chứa nút menu, chia 3 nhóm. Cửa sổ thấp thì các nút tự thu lại (`UpdateMenuHeight`) |
| `wordsGroupLabel`, `practiceGroupLabel`, `competeGroupLabel` | SpacedLabel | Tên nhóm chữ nhỏ in hoa: TỪ VỰNG, LUYỆN TẬP, THI ĐUA |
| `overviewButton` | Button | Tổng quan, nằm trên cùng, không thuộc nhóm nào |
| `courseButton`, `folderButton`, `mistakeButton` | Button | Nhóm TỪ VỰNG: Khóa học, Thư mục của tôi, Sổ lỗi |
| `studyButton`, `typeButton`, `matchButton` | Button | Nhóm LUYỆN TẬP: Học lật thẻ, Gõ đáp án, Ghép cặp |
| `challengeButton`, `rushButton`, `leaderboardButton` | Button | Nhóm THI ĐUA: Thử thách, Đua từ, Bảng xếp hạng |
| `adminButton` | Button | Quản trị, đứng riêng dưới ba nhóm. Chỉ hiện khi `Session.CurrentUser.IsAdmin` |
| `mistakeButton` | Button | Bên phải có số cam = số từ trong sổ lỗi (`StudyStore.GetMistakes().Count`, #12), đếm lại mỗi lần đổi màn |
| `accountButton` | AccountButton | Ô tài khoản ở cuối cột menu: chữ cái đầu trong hình tròn, tên, dòng dưới "User" hoặc "Admin". Bấm vào thì mở `ProfileScreen` (mục 14) |
| `settingsButton` | StudyButton | Bánh răng cạnh ô tài khoản. Bấm vào thì mở `SettingsScreen` (mục 13) bằng `OpenSettings()` |
| `contentPanel` | Panel, Dock Fill | Chỗ hiện màn hình con, đổi bằng `ShowScreen(screen)` |
| `rootPanel` | Panel, Dock Fill | Bọc menu, `contentPanel` và lớp nền mờ, để mở và đóng Cài đặt trong một lần vẽ |

Nút đang chọn có nền `#E3F5F1` và chữ đậm. Giữ phím tắt trong `ProcessCmdKey` để chuyển phím bấm cho `StudyScreen` khi màn Học đang mở.
**Khác bản trước:** menu chia nhóm; "Thư mục" đổi thành "Thư mục của tôi", "Học thẻ" thành "Học lật thẻ"; bỏ dòng "Đã lưu vào máy" vì dữ liệu nằm trên SQL Server, thay bằng ô tài khoản.

**Xong khi:** admin thấy nút Quản trị, lan không thấy; bấm từng nút menu thì hiện đúng màn; số ở nút Sổ lỗi đúng.

## 1. Tổng quan · `OverviewScreen`

![Màn Tổng quan](assets/gui/1-overview-app.png)

Trên cùng là tên người dùng và chuỗi ngày học. Khung chính có cột nút luyện tập bên trái và ba ô hoạt động bên phải. Bên dưới là dải cả bộ từ, rồi thẻ từ lớn cạnh bảng xếp hạng hôm nay.

Vị trí các khung tính trong `ArrangeFeed()` (`OverviewScreen.Layout.cs`), chạy lại mỗi khi đổi cỡ cửa sổ. Số đo dưới đây là bề ngang của phần nội dung trên màn 100%:

| Cửa sổ | Hàng dưới |
|---|---|
| Hẹp hơn 1080 | Thẻ từ, xếp hạng |
| Từ 1080 | Thêm khung bài học |
| Từ 1400 | Thêm lịch ngày học |
| Cao từ khoảng 935 trở lên | Hai hàng: thẻ từ cạnh xếp hạng, lịch cạnh bài học |

![Tổng quan trên màn rộng](assets/gui/1-overview-wide-app.png)

| Tên | Loại | Làm gì |
|---|---|---|
| `feedPanel` | Panel, Dock Fill | Chứa mọi khung của màn. Chỉ có thanh cuộn khi cửa sổ thấp hơn nội dung |
| `avatarBox`, `usernameLabel` | AvatarBox, Label | Chữ cái đầu và tên đăng nhập (`Session.CurrentUser`). Bấm thì mở Hồ sơ |
| `streakLabel` | ChipLabel, hình ngọn lửa | "7 ngày" (`ActivityStore.GetStreak()`, #38). Chưa có chuỗi thì ghi "0 ngày" và ngọn lửa màu xám. Rê chuột thấy chuỗi dài nhất |
| `ratingLabel` | ChipLabel, hình ngôi sao | Điểm trình độ (#46, tùy chọn). Điểm bằng 0 thì ẩn |
| `remainingLabel`, `studyNowButton` | Label, StudyButton | "18 từ chưa thuộc" và nút "Học ngay" (mở màn Học với tất cả thư mục). Thuộc hết thì nút ghi "Ôn lại". Chưa có từ nào thì nút ghi "Thêm từ" và mở màn Thư mục |
| `typeButton`, `matchButton`, `rushButton`, `addWordButton` | StudyButton | Gõ đáp án, Ghép cặp, Đua từ (kỷ lục ở mép phải), Thêm từ (mở màn Thư mục) |
| `challengeCard` | ActivityCard, hình `Answers` | Thử thách hôm nay (#15): điểm và mười ô tròn đúng, sai. Chưa làm thì mười ô trống và nút "Làm thử thách" |
| `courseCard` | ActivityCard, hình `Ring` | Bài đã mở đầu tiên mà chưa xong (`CourseStore.GetLessons`, #39), vòng tròn "6/10". Bấm thì học bài đó; không có bài thì sang Khóa học |
| `mistakeCard` | ActivityCard, hình `Paper` | Từ sai nhiều nhất trong Sổ lỗi và số từ trong sổ. Bấm thì luyện gõ các từ đó (`TypeAnswerScreen.Start`); sổ trống thì mở Sổ lỗi |
| `deckStrip` | DeckStrip | Mỗi vạch là một từ: xanh đã nhớ, cam cần ôn, xám chưa học. Bộ từ lớn thì các vạch dính thành ba đoạn theo tỉ lệ. Bấm thì sang Thư mục |
| `wordCard` | WordCard | Một từ của người học, chọn bằng `PickWordForCard`. Bấm thẻ, Enter hoặc Space để xem nghĩa và câu ví dụ, bấm lần nữa để giấu. Chỉ để xem, không lưu mức nhớ |
| `rankPanel`, `leaderboardButton` | CardPanel, StudyButton | Những người đứng đầu thử thách hôm nay, mỗi người một `HomeRow` tạo bằng code, khung cao tới đâu hiện tới đó. Nút mở Bảng xếp hạng. Chưa ai làm thì hiện `rankEmptyLabel` |
| `lessonPanel`, `coursesButton` | CardPanel, StudyButton | Các bài của khóa đang học kèm số từ đã nhớ. Bấm một bài thì học bài đó, bài còn khóa thì mờ. Nút mở màn Khóa học |
| `studyCalendar`, `calendarCountLabel`, `profileButton` | StudyCalendar, Label, StudyButton trong `calendarPanel` | Lịch các ngày có học, chuỗi dài nhất và nút mở Hồ sơ |
| `seasonRow` | HomeRow trong `rowsPanel` | Tên thư mục theo mùa đang mở (`FolderStore.GetSeasonal()`, #43). Bấm thì sang Khóa học. Không có thì ẩn cả khung |

`ActivityCard`, `HomeRow`, `WordCard` và `DeckStrip` nằm trong `Controls/` và cùng kế thừa `ClickableControl`, lớp lo phần rê chuột, phím Tab, Enter và Space.
Màn Tổng quan đọc lại số liệu mỗi lần mở. Nếu hàm trong `Data/` còn trả 0 hoặc danh sách rỗng, chỗ tương ứng hiện 0 hoặc ẩn. Khi hàm trả dữ liệu thật, màn sẽ hiện số mới mà không cần sửa giao diện.

**Cách kiểm tra.** Ở kích thước 1280 x 800, khi Admin không đăng banner và không có thư mục theo mùa, cả trang phải hiện mà không cần cuộn. Bấm từng nút và từng ô để kiểm tra màn đích. Đăng nhập bằng tài khoản mới để xem lúc chưa có từ và chuỗi ngày bằng 0.

## 2. Thư mục và từ vựng · `FolderScreen`

![Màn Thư mục](assets/gui/2-folders.png)

Từ trái sang phải là menu chung, cột thư mục rộng 260 và bảng từ. Phía trên bảng là tên thư mục, dòng "24 từ · đã nhớ 17 · đang trong sổ lỗi 3" và nút Học thư mục này ở góc phải. Hàng kế tiếp có ô tìm kiếm, nút Nhập nhiều từ và nút Thêm từ.

| Tên | Loại | Làm gì |
|---|---|---|
| `folderListBox` | ListBox | Danh sách thư mục kèm số từ; chọn thì bảng bên phải đổi. "Chưa phân loại" có biểu tượng khóa |
| `newFolderButton` | StudyButton | "+ Thư mục mới" dưới danh sách: hỏi tên rồi `FolderStore.Add` |
| `renameFolderButton`, `deleteFolderButton` | Button nhỏ | Bút chì và thùng rác hiện ở thư mục đang chọn. Đổi tên; xóa có hỏi lại. Thư mục số 1 không có hai nút này |
| `folderTitleLabel`, `folderInfoLabel` | Label | Tên thư mục và dòng "N từ · đã nhớ X · đang trong sổ lỗi Y" |
| `importButton` | StudyButton | **Sáng tạo #15:** "Nhập nhiều từ", mở hộp thoại Nhập nhiều từ |
| `addWordButton` | StudyButton | "+ Thêm từ", mở hộp thoại Thêm từ |
| `searchPanel`, `searchTextBox` | InputPanel, TextBox | Khung bo góc có kính lúp, viền xanh khi đang gõ. Gõ tới đâu lọc tới đó theo cột Từ hoặc Nghĩa (sự kiện TextChanged) |
| `wordGrid` | DataGridView | Cột: Từ, Nghĩa, Phiên âm, Mức nhớ (chữ Chưa học / Quên / Khó / Nhớ / Dễ), hai cột cuối là nút sửa và xóa, không có tiêu đề |
| `editColumn`, `deleteColumn` | Cột nút trong `wordGrid` (DataGridViewButtonColumn) | Biểu tượng vẽ bằng `Icons`, rê chuột vào thì đậm lên. Bút chì mở hộp thoại ở chế độ Sửa, thùng rác hỏi "Bạn có chắc muốn xóa từ này?" rồi xóa. Bắt bằng sự kiện `CellContentClick` |
| `countLabel` | Label trong `searchPanel` | "8 / 24 từ" ở mép phải ô tìm, chỉ hiện khi đang lọc |
| `emptyLabel` | Label | Hiện giữa bảng khi thư mục chưa có từ hoặc không có từ nào khớp |
| `studyFolderButton` | StudyButton | "Học thư mục này": `StudyScreen.StartFolder(folderId)`. Thư mục trống thì nút bị khóa |

**Không làm:** nút "Gõ đáp án" ở góc dưới (muốn luyện gõ thì vào menu Gõ đáp án).

![Hộp thoại Thêm từ](assets/gui/2a-add-word.png)

**Hộp thoại Thêm/Sửa từ** (`Dialogs/AddCardDialog`) đã có trong bản chạy thử. Khi thêm, đặt tiêu đề “Thêm từ vào "<tên thư mục>"”. Khi sửa, dùng tiêu đề "Sửa từ" và điền sẵn dữ liệu.

| Tên | Loại | Làm gì |
|---|---|---|
| `folderComboBox` | ComboBox | Chọn thư mục, mặc định là thư mục đang mở |
| `wordTextBox`, `meaningTextBox` | TextBox | Bắt buộc. `MaxLength` 100 và 255 |
| `pronunciationTextBox`, `memoryNoteTextBox` | TextBox | Hai ô cạnh nhau: Phiên âm (`MaxLength` 100), Mẹo nhớ (500) |
| `exampleTextBox`, `translationTextBox` | TextBox | Câu ví dụ, Câu dịch (`MaxLength` 500) |
| `errorLabel` | Label | Nền cam nhạt: thiếu từ/nghĩa, hoặc `FlashcardStore.Exists(word, meaning)` trả true: *"Từ "curious – tò mò" đã có trong thư mục này."* |
| `cancelButton`, `saveButton` | Button | Hủy (`DialogResult.Cancel`), Lưu từ (gán `Card`, `DialogResult.OK`; màn Thư mục gọi `Add` hoặc `Update`) |

Đổi các tên ô ở bản chạy thử như `word`, `meaning`… theo bảng trên. Bản chạy thử đang cho `MaxLength` là 300 và 1000, nên dữ liệu quá dài sẽ báo lỗi khi lưu.

![Hộp thoại Nhập nhiều từ](assets/gui/2b-import-words.png)

**Hộp thoại Nhập nhiều từ** (`Dialogs/ImportWordsDialog`, sáng tạo #15). Tiêu đề "Nhập nhiều từ cùng lúc", dòng hướng dẫn "Mỗi dòng một từ, viết theo dạng: từ - nghĩa".

| Tên | Loại | Làm gì |
|---|---|---|
| `inputTextBox` | TextBox, Multiline | "Danh sách": dán nhiều dòng; TextChanged thì tách từng dòng bằng `Split(" - ")` |
| `previewListBox` | ListBox | "Xem trước": mỗi dòng ghi **Đúng** kèm từ, nghĩa; hoặc **Lỗi** kèm số dòng và lý do |
| `summaryLabel` | Label | "Sẽ thêm N từ · bỏ qua M dòng lỗi"; từ đã có cũng bỏ qua |
| `cancelButton`, `importButton` | Button | Hủy; "Thêm N từ": `FlashcardStore.Add` từng dòng đúng vào thư mục đang mở |

**Xong khi:** tạo 2 thư mục, đổi tên 1, xóa 1 (từ trong đó về "Chưa phân loại"); thêm 5 từ, sửa 1, xóa 1; thêm trùng thì báo; tìm "tò mò" ra curious; bấm Học thư mục này thì vào đúng thư mục.

## 3. Học lật thẻ · `StudyScreen`

![Màn Học](assets/gui/3-study.png)

Thanh trắng trên cùng cao 72, hiện thư mục đang học, tiến độ vòng và nút Kết thúc. Cột giữa rộng 790 có thẻ lớn, nút lật và 4 nút đánh giá.

| Tên | Loại | Làm gì |
|---|---|---|
| `folderComboBox` | ComboBox | Dưới chữ "Đang học": chọn thư mục hoặc "Tất cả" |
| `roundLabel`, `progressBar` | Label, ProgressBar | "Vòng 2 · 3/10" |
| `finishButton` | Button | "Kết thúc": về Tổng quan |
| `cardPanel` | Panel | Nhãn TỪ VỰNG / CỤM TỪ, từ, phiên âm; dưới gạch là nghĩa, câu ví dụ (từ được tô nền xanh), câu dịch, mẹo nhớ. Phần dưới gạch ẩn tới khi lật |
| `speakButton` | Button tròn cạnh từ | Đọc từ bằng giọng của Windows (đã có trong bản chạy thử), không cần mạng. Máy không có giọng tiếng Anh thì nút mờ, ToolTip "Máy chưa có giọng đọc tiếng Anh"; bấm vào thì hỏi mở cài đặt giọng đọc (`ms-settings:speech`) |
| `flipButton` | Button | "Lật thẻ · Space" |
| `againButton`, `hardButton`, `goodButton`, `easyButton` | Button | "1 · Quên", "2 · Khó" (dòng dưới: vào sổ lỗi), "3 · Nhớ", "4 · Dễ" (bỏ khỏi sổ lỗi). Phím **1–4**. Chỉ bấm được sau khi lật. Bấm thì gọi `StudyStore.SaveResult` rồi sang thẻ tiếp |
| `sessionLabel` | Label | Bên phải thanh trên: "Nhớ tốt 5 · Vào sổ lỗi 2", đếm từ lúc mở màn |

Phím tắt: dùng lại hàm `ProcessCmdKey` có sẵn trong `MainWindow` (Space, 1–4), `MainWindow` chuyển phím cho màn này. Code vẽ và lật thẻ (`RenderCard`, `FitWordLabel`) cũng lấy từ `MainWindow`.
**So với bản chạy thử:** bỏ nút trước/sau (phím ←/→) và chữ hẹn giờ "1 phút / 10 phút / 1 ngày / 4 ngày" trên 4 nút, vì app học theo vòng, không hẹn lịch ôn.
Thư mục trống: báo *"Thư mục này chưa có từ. Hãy thêm từ trước."*
**Không làm:** thanh chọn "Lật thẻ · Gõ đáp án · Điền vào câu" (chuyển màn bằng menu trái), nút quay lại, khung "Thứ tự vòng này".

**Cách kiểm tra.** Học một thư mục 10 từ qua 3 vòng. Mỗi vòng phải đủ 10 từ và không lặp. So thẻ cuối của một vòng với thẻ đầu vòng sau, rồi mở lại app để kiểm tra kết quả đánh giá đã lưu.

## 4. Gõ đáp án · `TypeAnswerScreen`

![Màn Gõ đáp án](assets/gui/4-type-answer.png)

Thanh trên cùng giống màn Học: ô chọn thư mục, tiến độ, nút Kết thúc. Giữa là thẻ lớn để gõ.

| Tên | Loại | Làm gì |
|---|---|---|
| `sourceLabel`, `folderComboBox` | Label, ComboBox | Dưới chữ "Đang luyện": chọn thư mục hoặc "Tất cả". Mở từ Sổ lỗi thì chữ là "Đang luyện Sổ lỗi" |
| `progressLabel`, `progressBar` | Label, ProgressBar | "Từ 4/10", bên phải "Đúng 2 · Sai 1" |
| `meaningLabel` | Label | Dưới chữ "GÕ TỪ TIẾNG ANH CÓ NGHĨA LÀ": nghĩa tiếng Việt cần đoán, dòng dưới là câu dịch làm ví dụ |
| `answerPanel`, `answerTextBox` | InputPanel, TextBox | Nhấn **Enter** để chấm; đã chấm rồi thì Enter sang từ tiếp |
| `checkButton` | Button | "Kiểm tra": chấm đáp án |
| `hintButton` | Button viền đứt | "Gợi ý chữ cái đầu": hiện `c _ _ _ _ _ _` |
| `resultLabel` | Label | Trong khung cam nhạt: **✕ Sai** · "Đáp án đúng: curious · đã ghi vào sổ lỗi"; đúng thì **Đúng** nền xanh. Không chỉ đổi màu |
| `diffPanel` | FlowLayoutPanel | **Sáng tạo #16:** hai hàng ô chữ "Bạn gõ" và "Đáp án"; chữ sai viền cam, dòng dưới "Bạn thiếu 1 chữ (viền cam)." |
| `nextButton` | Button | "Từ tiếp theo", nằm đúng chỗ nút Kiểm tra sau khi chấm |
| `finishButton` | Button | "Kết thúc": về Tổng quan |

Khi chấm, bỏ khoảng trắng ở hai đầu và bỏ qua khác biệt hoa thường. Sai chính tả vẫn tính sai. Nếu ô trống, hiện *"Bạn chưa nhập đáp án"* và chưa tính sai. Màn này đặt quy tắc chấm trong `public static bool CheckAnswer(typed, answer)` để Thử thách và Đua từ dùng cùng cách.
Màn khác mở màn này với danh sách từ cho trước bằng `Start(List<Flashcard>)` (Sổ lỗi dùng khi bấm Luyện lại).
Gõ sai thì gọi `StudyStore.SaveResult` với mức 1 và nội dung vừa nhập. Gõ đúng thì lưu mức 3 để đưa từ ra khỏi Sổ lỗi.
**Không làm:** thanh chọn "Lật thẻ · Gõ đáp án · Điền vào câu", nút quay lại, khung "Thử 4 trường hợp kiểm thử" (chỉ để nhóm tự thử), khung "Cách app chấm" còn thấy trong ảnh thiết kế ở trên.

**Xong khi:** gõ `curious` → Đúng; ` Curious` → Đúng; `curios` → Sai, chỉ ra thiếu chữ u; để trống → nhắc nhập; gõ đúng một từ trong sổ lỗi thì từ đó ra khỏi sổ.

## 5. Sổ lỗi · `MistakeScreen`

![Màn Sổ lỗi](assets/gui/5-mistakes.png)

Trên cùng: tiêu đề "Sổ lỗi", dòng "Những từ bạn gõ sai hoặc chọn Quên / Khó. Trả lời đúng là từ tự ra khỏi sổ.", nút Luyện lại. Dưới là các nút lọc dạng viên thuốc và bảng. Cột phải rộng 270.

| Tên | Loại | Làm gì |
|---|---|---|
| `filterAllButton`, `filterTypedButton`, `filterForgotButton` | Button | "Tất cả · 7", "Gõ sai · 4" (có `LastWrongAnswer`), "Quên / Khó · 3". Nút đang chọn nền đậm |
| `mistakeGrid` | DataGridView | Từ, Nghĩa, Bạn đã gõ (chữ cam, "—" nếu không gõ), Số lần sai, Lý do. Sắp theo số lần sai giảm dần |
| `retryButton` | Button | "Luyện lại các từ sai": `TypeAnswerScreen.Start(các từ trong sổ)` rồi chuyển sang màn Gõ đáp án |

Cột phải có khung "Khi nào từ ra khỏi sổ?": gõ đúng, hoặc chọn Nhớ / Dễ khi lật thẻ.
**Nếu còn thời gian:** nút "Xuất ra file" và khung "Ưu tiên ở vòng tới" (3 từ sai nhiều nhất).

**Cách kiểm tra.** Gõ sai 2 từ rồi mở Sổ lỗi để xem cả 2 từ. Luyện lại đúng cả hai và kiểm tra sổ đã trống.

## 6. Ghép cặp · `MatchScreen` (tùy chọn)

![Màn Ghép cặp](assets/gui/6-match.png)

Chỉ làm màn này nếu đạt Mốc 2 (18/11). Thanh trên cùng có "Ghép cặp · 6 từ ngẫu nhiên", tên thư mục, thời gian, số cặp đã ghép, số lần nhầm và nút Chơi lại. Bên dưới là câu hướng dẫn và 2 cột nút.

| Tên | Loại | Làm gì |
|---|---|---|
| `wordTable`, `meaningTable` | TableLayoutPanel | 6 nút từ bên trái, 6 nút nghĩa bên phải (xáo). Đang chọn: viền xanh đậm; ghép đúng: nền xanh nhạt, dấu ✓, không bấm được nữa |
| `matchTimer`, `timeLabel` | Timer, Label | "Thời gian 00:42", tăng mỗi giây, dừng khi ghép xong |
| `matchedLabel`, `wrongCountLabel` | Label | "Đã ghép 2/6", "Ghép nhầm 1" (chỉ đếm trong trò chơi, không lưu vào file dữ liệu) |
| `restartButton` | Button | "Chơi lại": lấy 6 từ khác, đặt lại giờ và số lần nhầm |

Câu hướng dẫn: *"Bấm một từ tiếng Anh, rồi bấm nghĩa đúng của nó. Ghép hết 6 cặp để xem thời gian."*

**Xong khi:** ghép hết 6 cặp thì hiện thời gian và số lần nhầm.

---

# Màn mới (phạm vi Admin / User)

Các màn dưới đây đã có file trong code và đang hiển thị dòng "(đang làm, #số issue)". Nếu phụ trách một màn, hãy đặt control theo bảng trong Designer rồi viết tiếp các hàm có chú thích `TODO (#số issue)`.

## 7. Đăng nhập · `LoginDialog` (#36)

![Hộp đăng nhập](assets/gui/7-login.png)

Hộp thoại rộng 420, cao 460 và nằm giữa màn hình. Mở hộp thoại trước `MainWindow` theo chú thích trong `Program.cs`. Ảnh bên trái minh họa đăng nhập, ảnh bên phải minh họa đăng ký.

| Tên | Loại | Làm gì |
|---|---|---|
| `LogoBox`, `titleLabel` | Control, Label | Logo có sẵn và chữ "Đăng nhập" hoặc "Tạo tài khoản" |
| `usernamePanel`, `usernameTextBox` | InputPanel, TextBox | Đăng ký dùng 3 đến 20 ký tự, gồm chữ không dấu và số. Cả ba ô nhập đều nằm trong InputPanel |
| `passwordTextBox` | TextBox | Che chữ, `MaxLength` 50. Đăng ký: ít nhất 6 ký tự |
| `confirmPasswordPanel`, `confirmPasswordTextBox` | InputPanel, TextBox | Chỉ hiện khi đăng ký, phải giống ô trên |
| `errorLabel` | Label | Nền cam nhạt, mỗi lỗi một câu. Đăng nhập sai: "Sai tên đăng nhập hoặc mật khẩu" |
| `loginButton` | Button | `AcceptButton` (nhấn Enter). Gọi `UserStore.Login` hoặc `UserStore.Register` |
| `modeLinkLabel` | LinkLabel | "Chưa có tài khoản? Đăng ký" / "Đã có tài khoản? Đăng nhập": đổi qua lại hai chế độ |
| `exitButton` | Button | Thoát: tắt app |

App đưa người dùng vào màn Tổng quan sau khi lưu xong tài khoản và thư mục mặc định. Muốn đổi mật khẩu thì vào **Cài đặt**, tab Tài khoản (mục 13).

**Xong khi:** admin/admin123 và lan/123456 vào được; đăng ký tuan/abc123 rồi đăng nhập lại được; đăng ký "Lan" thì báo trùng; mật khẩu "abc" thì báo quá ngắn.

## 8. Khóa học · `CourseScreen` (#39, #43)

![Màn Khóa học](assets/gui/8-course.png)

Ba cột giống màn Thư mục: menu chung, cột khóa học (rộng 260), danh sách bài.

| Tên | Loại | Làm gì |
|---|---|---|
| `courseListBox` | ListBox, rộng 260 | `CourseStore.GetAll()`, ghi kèm "1/3 bài" (số bài đã xong / tổng số bài) |
| `eventPanel` | Panel nền `#13544E` | #43: mỗi thư mục theo mùa đang diễn ra là một thẻ: tên, "ĐANG DIỄN RA · ĐẾN 31/12", "6/10 đã nhớ", nút Học. Không có thì ẩn |
| `courseTitleLabel` | Label | Tên khóa đang chọn |
| `courseInfoLabel` | Label | "3 bài · 30 từ" |
| `lessonPanel` | FlowLayoutPanel | `CourseStore.GetLessons(courseId)`. Mỗi bài là một CardPanel tạo bằng code. Bài xong: dấu ✓, nút "Ôn lại". Bài đang mở: số bài, nút "Học". Bài khóa: mờ, biểu tượng khóa, "Nhớ 8/10 từ bài 1 để mở" |
| Nút Học trong mỗi bài | Button | Gọi `StudyLesson(folderId)` (đã viết sẵn): mở màn Học lật thẻ với thư mục của bài đó |

Dưới cột khóa học ghi: "Khóa học do Admin soạn. Muốn tự thêm từ thì vào Thư mục của tôi."

**Xong khi:** lan thấy bài 1 xong, bài 2 mở, bài 3 khóa; học bài 2 tới 8/10 rồi quay lại thì bài 3 mở; minh thấy bài 2 còn khóa và bài đó không có trong ô chọn thư mục của màn Học.

## 9. Thử thách hằng ngày · `ChallengeScreen` (#15)

![Màn Thử thách](assets/gui/9-challenge.png)

Dùng bố cục của màn Gõ đáp án và bỏ nút gợi ý cùng khung so từng chữ. Ba phần nằm chung một vùng và chỉ hiện lần lượt theo trạng thái: `startPanel` trước khi làm, phần làm bài và `donePanel` khi kết thúc. Hai panel ở bên phải ảnh được thu nhỏ để minh họa đủ cả ba phần.

| Tên | Loại | Làm gì |
|---|---|---|
| `progressLabel`, `progressBar` | Label, ProgressBar | "Từ 4/10", bên phải "Đúng 3 · Sai 0". Dãy 10 ô dưới thẻ cho biết câu nào đã làm |
| `timeLabel`, Timer | Label, Timer | Đếm lên từ 0:00, dừng khi xong 10 từ |
| `meaningLabel` | Label | Nghĩa tiếng Việt cần đoán, dòng dưới là câu dịch. Từ lấy bằng `ChallengeStore.GetTodayCards()`: 10 từ, mọi người cùng thứ tự |
| `answerPanel`, `answerTextBox`, `checkButton` | InputPanel, TextBox, Button | Nút Kiểm tra nằm bên phải ô nhập, Enter cũng chấm. Chấm bằng `TypeAnswerScreen.CheckAnswer`; sai thì `StudyStore.SaveResult(id, 1, typed)` để từ vào sổ lỗi |
| `startPanel` | Panel | Ngày, luật ngắn ("10 từ chung cho cả lớp · mỗi người một lượt · bằng điểm thì ai nhanh hơn xếp trên"), nút Bắt đầu (gọi `ChallengeStore.Begin`) |
| `donePanel` | Panel | Điểm "8/10", "2:05 · hạng 2", 10 từ đánh dấu đúng sai, "Từ sai đã vào sổ lỗi", nút Xem bảng xếp hạng ở góc phải trên (đã viết sẵn `OpenLeaderboard`) |

Sau mỗi câu đã chấm, gọi `ChallengeStore.UpdateScore(score, seconds)` để giữ điểm nếu người chơi thoát giữa chừng.

**Kiểm thử #15 trên Windows (SQL Server Express, dùng DB thử nghiệm):**

1. Trên ngày chưa có lượt của hai tài khoản thử, mở Tổng quan → Làm ngay bằng lan và minh. Đối chiếu thứ tự các từ khi dùng cùng bộ từ. Nếu seed đã tạo lượt hôm nay thì dùng hai tài khoản User thử mới.
2. Thử Enter khi ô trống (không mất câu), gõ đúng có chữ hoa, rồi gõ sai. Sau đó mở Sổ lỗi và Tổng quan: từ sai xuất hiện và chuỗi ngày được ghi.
3. Rời màn hình giữa chừng và quay lại (thử thêm sau khi đóng app): điểm/thời gian câu cuối đã chấm không đổi; danh sách có đúng/sai/chưa trả lời và không có nút làm lại.
4. Dùng admin thử cùng bộ từ: vẫn xem được điểm, không xuất hiện ở bảng Hôm nay hoặc 7 ngày. Với hai User cùng điểm, lượt tốn ít giây đứng trước. Tab 7 ngày không cộng lượt cũ hơn 6 ngày.
5. Trên DB thử đã có lịch, xác nhận bộ từ lấy đúng thư mục Admin chỉ định; thư mục được chọn có dưới 5 từ thì không thể bắt đầu. Kiểm tra ba panel ở kích thước cửa sổ nhỏ nhất và mức DPI 150%.

## 10. Đua từ · `RushScreen` (#41)

![Màn Đua từ](assets/gui/10-rush.png)

Trong 3 phút, người chơi cố gõ đúng càng nhiều từ càng tốt. Lượt chơi dừng khi sai 3 lần. Chỉ dùng Enter để nộp đáp án. Màn này không có nút Kiểm tra. `startPanel` và `endPanel` nằm chung vùng với phần chơi.

| Tên | Loại | Làm gì |
|---|---|---|
| `scoreLabel` | Label | Số từ gõ đúng trong lượt này |
| `livesPanel` | Panel | 3 trái tim vẽ bằng `Icons`; mất một mạng thì một tim rỗng |
| `rushTimer`, `timeLabel` | Timer, Label | Đếm ngược từ 3:00; dưới 10 giây thì chữ chuyển cam |
| `meaningLabel` | Label | Từ ngẫu nhiên trong `FlashcardStore.GetAll()`; dùng hết thì xáo lại |
| `answerTextBox` | TextBox | Enter thì chấm bằng `TypeAnswerScreen.CheckAnswer`. Ô trống tính là sai |
| `feedbackLabel` | Label | Nền cam nhạt: "Sai · Đáp án đúng: receipt", hiện 1 giây rồi sang từ khác |
| `startPanel`, `bestLabel` | Panel, Label | "3 phút · 3 mạng", "Kỷ lục của bạn: 19" (`RushStore.GetBest()`), nút Bắt đầu. Dưới 10 từ thì báo "Cần ít nhất 10 từ để chơi" |
| `endPanel` | Panel | "Hết giờ" hoặc "Hết mạng", điểm, "Kỷ lục mới!" nếu vượt, nút Chơi lại và Xem bảng xếp hạng. Gọi `RushStore.Save(score)` |

Đua từ không ghi vào sổ lỗi.

**Xong khi:** sai 3 lần thì dừng ngay; để yên 3 phút thì dừng; phá kỷ lục thì hiện "Kỷ lục mới!"; sổ lỗi không thêm từ nào.

## 11. Bảng xếp hạng · `LeaderboardScreen` (#45)

![Màn Bảng xếp hạng](assets/gui/11-leaderboard.png)

Dùng lại kiểu nút lọc và bảng của màn Sổ lỗi. Bảng xếp hạng chỉ tính tài khoản User. Tiêu đề và 4 tab nằm cùng hàng. Khung bảng cao vừa số dòng, nhiều quá thì tự cuộn (`UpdateGridHeight`). Chưa có ai thì hiện `emptyLabel`.

| Tên | Loại | Làm gì |
|---|---|---|
| `todayButton`, `weekButton`, `rushTabButton`, `streakButton` | Button dạng viên thuốc | 4 tab: Hôm nay (điểm thử thách hôm nay, bằng điểm thì ai ít giây hơn đứng trên), 7 ngày (tổng điểm 7 ngày gần nhất), Đua từ (kỷ lục mỗi người), Chuỗi ngày (số ngày học liên tiếp hiện tại) |
| `rankGrid` | DataGridView | Hạng, Tên, Điểm, Chi tiết. 10 dòng đầu. Hạng 1 đến 3 có huy chương và chữ đậm; dòng của mình (`IsMe`) nền `#E3F5F1`, ghi thêm "· bạn" |
| `yourRankpanel` | CardPanel | Ngay dưới bảng: "Bạn đang ở Hạng 14", chỉ hiện khi người đang đăng nhập nằm ngoài top 10 |

Màn khác mở đúng tab bằng `ShowTab(LeaderboardScreen.TodayTab)` (có sẵn 4 hằng `TodayTab`, `WeekTab`, `RushTab`, `StreakTab`). Hàm `ShowTab` đã chọn đúng hàm trong `Data/` cho từng tab, chỉ còn đổ vào `rankGrid`. Nên làm tab Chuỗi ngày trước vì hàm đã có ở #38.

**Xong khi:** tab Đua từ hiện minh 21 rồi lan 19; tài khoản mới làm thử thách xong thì có tên ở tab Hôm nay đúng hạng; không tab nào có admin.

## 12. Quản trị · `AdminScreen` (#40, #42, #43, #44)

Chỉ tài khoản Admin thấy màn này. Cùng hàng với tiêu đề "Quản trị" có 5 tab: Khóa học, Theo mùa, Thử thách, Người dùng và Banner. Khi bấm một tab, `ShowTab(panel)` đưa UserControl tương ứng vào `tabContentPanel`. Mỗi tab nằm trong một file riêng ở `Screens/Admin/` để các thành viên dễ chia việc. #40 phụ trách khung tab và tab Khóa học.

### 12a. Tab Khóa học · `AdminCoursePanel` (#40)

![Quản trị, tab Khóa học](assets/gui/12a-admin-course.png)

| Tên | Loại | Làm gì |
|---|---|---|
| `courseListBox`, `addCourseButton`, `renameCourseButton`, `deleteCourseButton` | ListBox, Button | `CourseStore.Add`, `Update`, `Delete`. Xóa khóa thì hỏi lại; các bài thành thư mục thường, từ không mất |
| `descriptionTextBox` | TextBox, Multiline | Mô tả khóa, lưu bằng `CourseStore.Update` |
| `lessonPanel` | FlowLayoutPanel | Mỗi bài một dòng: số bài, tên, số từ, nút lên và xuống (`MoveLesson(folderId, -1)` hoặc `1`), nút Gỡ (`RemoveLesson`). Bài đầu mờ nút lên, bài cuối mờ nút xuống |
| `folderComboBox`, `addLessonButton` | ComboBox, Button | Chỉ có thư mục của Admin chưa thuộc khóa nào. `CourseStore.AddLesson(courseId, folderId)`, thêm vào thành bài cuối |
| `noteLabel` | Label | "Sửa từ trong bài: vào Thư mục của tôi" |

Admin soạn từ ở Thư mục của tôi như User, rồi gắn thư mục vào khóa ở đây.

**Xong khi:** tạo khóa "Du lịch", thêm 2 thư mục làm bài 1 và 2, đổi thứ tự; lan thấy khóa mới với bài 1 mở, bài 2 khóa; xóa khóa thì 2 thư mục vẫn còn.

### 12b. Tab Theo mùa · `AdminSeasonPanel` (#43)

![Quản trị, tab Theo mùa](assets/gui/12b-admin-season.png)

| Tên | Loại | Làm gì |
|---|---|---|
| `seasonGrid` | DataGridView | Thư mục, Từ ngày, Đến ngày, Trạng thái (Sắp tới / Đang diễn ra / Đã hết, tính bằng `GetStatus` đã viết sẵn) |
| `folderComboBox` | ComboBox | Thư mục của Admin (`FolderStore.GetMine()`) |
| `startDatePicker`, `endDatePicker` | DateTimePicker | Tính cả ngày đầu và ngày cuối |
| `saveButton`, `clearButton` | Button | `FolderStore.SetSeason(id, start, end)` hoặc `ClearSeason(id)`. Ngày kết thúc trước ngày bắt đầu thì báo "Ngày kết thúc phải sau ngày bắt đầu." và không lưu |

Đặt ngày thì thư mục bị gỡ khỏi khóa học nếu đang là một bài. Bỏ ngày thì User không thấy nữa, từ sai vẫn nằm trong sổ lỗi.

**Xong khi:** đặt thư mục bắt đầu từ ngày mai thì lan chưa thấy; đổi thành hôm nay thì lan thấy ở Khóa học, Tổng quan và màn Học.

### 12c. Tab Thử thách · `AdminChallengePanel` (#42)

![Quản trị, tab Thử thách](assets/gui/12c-admin-challenge.png)

| Tên | Loại | Làm gì |
|---|---|---|
| `todayInfoLabel` | Label | "Hôm nay 3 người đã làm, cao nhất 9/10" (từ `ChallengeStore.GetRanking(DateTime.Today)`) |
| `scheduleGrid` | DataGridView | 14 dòng cho 14 ngày tới (`ChallengeStore.GetSchedule`). Cột Thư mục là DataGridViewComboBoxColumn: "Tự chọn" và các thư mục của Admin. Dòng hôm nay nền `#E3F5F1` |
| `saveButton` | Button | "Lưu 14 ngày": mỗi dòng gọi `ChallengeStore.SetFolder(date, folderId)`; "Tự chọn" thì `folderId` là `null` |

Ngày để "Tự chọn" thì app lấy từ mọi bài và thư mục theo mùa đang diễn ra.

**Xong khi:** chọn Giáng sinh cho hôm nay rồi đăng nhập tài khoản chưa làm thì 10 từ đều là từ Giáng sinh; đổi lại Tự chọn thì dòng hôm nay trong bảng `DailyChallenges` mất.

### 12d. Tab Người dùng · `AdminUserPanel` (#44)

![Quản trị, tab Người dùng](assets/gui/12d-admin-user.png)

| Tên | Loại | Làm gì |
|---|---|---|
| `userGrid` | DataGridView | `UserStore.GetAllUsers()`: Tên, Ngày tạo, Đã nhớ, Chuỗi ngày, Kỷ lục đua từ, Thử thách hôm nay. Chỉ tài khoản User |
| `resetPasswordButton` | Button | Chọn một dòng rồi bấm: hỏi lại bằng MessageBox (đã viết sẵn) "Đặt lại mật khẩu của lan về 123456?", Có thì gọi `UserStore.ResetPassword` |

**Xong khi:** thấy lan và minh với số khớp màn Tổng quan của từng người; đặt lại mật khẩu lan rồi đăng nhập lan/123456 được.

## 13. Cài đặt · `SettingsScreen`

![Màn Cài đặt](assets/gui/13-settings.png)

Mở từ nút bánh răng ở cuối menu. Cài đặt là khung nổi ở giữa cửa sổ, tối đa 1080 x 700, phần app phía sau nhòe và tối đi. Màn đang mở vẫn nằm bên dưới nên đóng Cài đặt là học tiếp được ngay. Cột trái rộng 264 có tên người dùng, các tab và nút Đăng xuất. Bên phải là tên tab, nút X và nội dung rộng 700 ở giữa, mỗi dòng gồm tên mục bên trái, giá trị hoặc nút bên phải.

| Tên | Loại | Làm gì |
|---|---|---|
| `avatarBox`, `usernameLabel`, `profileLinkLabel` | AvatarBox, Label, LinkLabel trong `sidePanel` | Tên đăng nhập và "Xem hồ sơ": đóng Cài đặt rồi mở Hồ sơ |
| `accountTabButton`, `appearanceTabButton` | StudyButton trong `sidePanel` | Tab Tài khoản và Giao diện, đổi bằng `ShowTab` |
| `logoutButton` | StudyButton trong `sidePanel` | Đăng xuất: gọi `Application.Restart()` để mở lại hộp đăng nhập |
| `pageTitleLabel`, `closeButton` | Label, StudyButton trong `headerPanel` | Tên tab đang mở và nút X. Phím Esc hoặc bấm ra ngoài khung cũng đóng |
| `nameValueLabel`, `roleValueLabel`, `joinedValueLabel` | Label trong `accountPanel` | Tên đăng nhập, loại tài khoản, ngày tham gia |
| `changePasswordButton` | StudyButton trong `accountPanel` | Mở hộp thoại `ChangePasswordDialog`: nhập mật khẩu hiện tại, mật khẩu mới và nhập lại lần nữa |
| `lightOption`, `systemOption`, `darkOption` | ThemeOption trong `appearancePanel` | Chế độ màu: Sáng, Theo hệ thống, Tối. Bấm thì cả cửa sổ đổi màu ngay và lựa chọn được lưu trên máy (`StudyTheme.SetMode`). Theo hệ thống là dùng cài đặt sáng, tối của Windows |

Nền mờ là `DimPanel` (`overlayPanel` của `MainWindow`): chụp menu và màn đang mở, làm nhòe rồi phủ tối. Hộp thoại Thêm từ cũng dùng lớp này qua `ShowOverlay`.

**Cách kiểm tra.** Kéo cửa sổ to nhỏ khi Cài đặt đang mở: khung vẫn ở giữa, nền mờ được chụp lại. Đang học dở thì mở Cài đặt rồi bấm Esc: vẫn đúng thẻ đó. Chọn Tối, tắt app rồi mở lại: app vẫn ở chế độ tối. Chọn Theo hệ thống rồi đổi sáng, tối trong Cài đặt của Windows: app đổi theo. Đổi mật khẩu, đăng xuất rồi đăng nhập bằng mật khẩu mới.

## 14. Hồ sơ · `ProfileScreen`

![Màn Hồ sơ](assets/gui/14-profile.png)

Mở từ ô tài khoản ở cuối menu, từ tên người dùng ở Tổng quan hoặc từ "Xem hồ sơ" trong Cài đặt. Màn chỉ hiện hồ sơ của người đang đăng nhập.

| Tên | Loại | Làm gì |
|---|---|---|
| `avatarBox`, `usernameLabel`, `roleLabel`, `factsLabel` | AvatarBox, Label trong `headerPanel` | Chữ cái đầu, tên, loại tài khoản, ngày tham gia |
| `settingsButton` | StudyButton | "Cài đặt tài khoản": `MainWindow.OpenSettings()` |
| `overviewTabButton`, `historyTabButton` | StudyButton trong `tabsPanel` | Tab Tổng quan và Lịch sử thử thách, đổi bằng `ShowTab` |
| `learnedCard`, `challengeCard`, `rushCard` | StatCard | Từ đã nhớ kèm thanh tiến độ, điểm thử thách lần gần nhất, kỷ lục Đua từ. Hai ô sau có đường biểu diễn 30 lượt gần nhất |
| `studyCalendar`, `calendarCountLabel` | StudyCalendar, Label trong `calendarPanel` | Mỗi ô là một ngày, ngày có học tô xanh. "Đã học 7 ngày" |
| `streakLabel`, `rankLabel`, `courseLabel` và dòng nhỏ bên dưới | ChipLabel, Label trong `summaryPanel` | Chuỗi ngày hiện tại và dài nhất, hạng thử thách hôm nay, số bài đã xong |
| `historyGrid`, `emptyLabel` | DataGridView, Label trong `historyPanel` | Mọi lượt thử thách: ngày, điểm, thời gian. Chưa làm lần nào thì hiện dòng chữ |

Số liệu lấy từ `ProfileStore` và các lớp `...Store` có sẵn.

**Cách kiểm tra.** Các con số phải khớp màn Tổng quan, Khóa học và Bảng xếp hạng. Tài khoản mới thì mọi số là 0 và tab Lịch sử có dòng chữ thay cho bảng.
