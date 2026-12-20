using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

internal sealed class AdminBannerPanel : UserControl
{
    private readonly ComboBox bannerPicker = new() { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Banner đã lưu" };
    private readonly TextBox titleBox = new() { MaxLength = 80, AccessibleName = "Tiêu đề banner" };
    private readonly TextBox descriptionBox = new() { MaxLength = 180, Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 62, AccessibleName = "Mô tả banner" };
    private readonly TextBox actionBox = new() { MaxLength = 24, AccessibleName = "Chữ trên nút banner" };
    private readonly ComboBox destinationBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Màn hình mở từ banner" };
    private readonly CheckBox publishedBox = new() { Text = "Hiện trên Tổng quan", AutoSize = true };
    private readonly Label statusLabel = new() { AutoSize = true, Margin = new Padding(8, 11, 3, 0), ForeColor = StudyTheme.Slate, AccessibleName = "Trạng thái lưu banner" };
    private readonly Label artworkLabel = new() { Text = "PNG hoặc JPG, tối đa 5 MB", AutoSize = true, Margin = new Padding(8, 11, 3, 0), ForeColor = StudyTheme.Slate };
    private readonly StudyButton removeButton = new() { Text = "Bỏ ảnh", Size = new Size(90, 36), Enabled = false };
    private readonly StudyButton deleteButton = new() { Text = "Xóa banner", Size = new Size(124, 36), Enabled = false, ForeColor = StudyTheme.Error };
    private readonly OverviewBannerView preview = new(preview: true);
    private byte[]? artwork;
    private int bannerId;
    private bool loading;

    public AdminBannerPanel()
    {
        SuspendLayout();
        AutoScroll = true;
        BackColor = StudyTheme.Canvas;

        var form = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 10F),
            Padding = new Padding(0, 4, 0, 14)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        destinationBox.Items.AddRange([ "Không có nút", "Học lật thẻ", "Khóa học", "Thử thách" ]);
        destinationBox.SelectedIndex = 0;
        var pickImageButton = new StudyButton { Text = "Chọn ảnh", Size = new Size(104, 36) };
        var saveButton = new StudyButton { Text = "Lưu banner", Size = new Size(124, 36), BackColor = StudyTheme.Teal, ForeColor = Color.White };
        var imageActions = ButtonRow(pickImageButton, removeButton, artworkLabel);

        AddRow(form, "Banner", bannerPicker);
        AddRow(form, "Tiêu đề", titleBox);
        AddRow(form, "Mô tả", descriptionBox);
        AddRow(form, "Mở màn hình", destinationBox);
        AddRow(form, "Chữ trên nút", actionBox);
        AddRow(form, "Ảnh minh họa", imageActions);
        AddRow(form, "Hiển thị", publishedBox);
        AddRow(form, "", ButtonRow(saveButton, deleteButton, statusLabel));
        AddRow(form, "Xem trước", preview);
        Controls.Add(form);

        // Màn này dựng bằng code nên phải tự khai báo cỡ gốc thì Windows mới phóng theo độ nét của màn hình
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ResumeLayout(false);
        PerformLayout();

        bannerPicker.SelectedIndexChanged += (_, _) => RunStoreAction(LoadSelection);
        titleBox.TextChanged += ContentChanged;
        descriptionBox.TextChanged += ContentChanged;
        actionBox.TextChanged += ContentChanged;
        destinationBox.SelectedIndexChanged += ContentChanged;
        pickImageButton.Click += (_, _) => ChooseArtwork();
        removeButton.Click += (_, _) => { artwork = null; RefreshPreview(updateArtwork: true); };
        saveButton.Click += (_, _) => SaveBanner();
        deleteButton.Click += (_, _) => DeleteBanner();
        Load += (_, _) => RunStoreAction(() => ReloadList(0));
    }

    private static FlowLayoutPanel ButtonRow(params Control[] controls)
    {
        var row = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true };
        row.Controls.AddRange(controls);
        return row;
    }

    private static void AddRow(TableLayoutPanel form, string label, Control control)
    {
        int row = form.RowCount++;
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        if (label.Length > 0)
        {
            form.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 7, 6, 4) }, 0, row);
        }

        control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(3, 3, 3, 7);
        form.Controls.Add(control, 1, row);
    }

    private void ReloadList(int selection)
    {
        var banners = BannerStore.GetAll();
        loading = true;
        try
        {
            bannerPicker.Items.Clear();
            bannerPicker.Items.Add("Tạo banner mới");
            foreach (var banner in banners) bannerPicker.Items.Add(banner);
            bannerPicker.SelectedIndex = banners.FindIndex(banner => banner.Id == selection) + 1;
        }
        finally
        {
            loading = false;
        }
        LoadSelection();
    }

    private void LoadSelection()
    {
        if (loading || bannerPicker.SelectedIndex < 0) return;

        var banner = bannerPicker.SelectedItem is BannerSummary item ? BannerStore.Get(item.Id) : null;
        loading = true;
        try
        {
            bannerId = banner?.Id ?? 0;
            titleBox.Text = banner?.Title ?? "";
            descriptionBox.Text = banner?.Description ?? "";
            actionBox.Text = banner?.ActionText ?? "";
            destinationBox.SelectedIndex = (int)(banner?.Destination ?? BannerDestination.None);
            artwork = banner?.Artwork;
            publishedBox.Checked = banner?.IsPublished == true;
            deleteButton.Enabled = bannerId > 0;
            statusLabel.Text = "";
            RefreshPreview(updateArtwork: true);
        }
        finally
        {
            loading = false;
        }
    }

    private OverviewBanner ReadEditor() => new(bannerId, titleBox.Text.Trim(), descriptionBox.Text.Trim(),
        destinationBox.SelectedIndex <= 0 ? "" : actionBox.Text.Trim(),
        (BannerDestination)Math.Max(0, destinationBox.SelectedIndex), artwork, publishedBox.Checked);

    private void ContentChanged(object? sender, EventArgs e)
    {
        if (!loading) RefreshPreview(updateArtwork: false);
    }

    private void RefreshPreview(bool updateArtwork)
    {
        actionBox.Enabled = destinationBox.SelectedIndex > 0;
        removeButton.Enabled = artwork is not null;
        artworkLabel.Text = artwork is null ? "PNG hoặc JPG, tối đa 5 MB" : "Đã chọn ảnh";
        var banner = ReadEditor();
        preview.SetContent(banner with { Title = banner.Title.Length > 0 ? banner.Title : "Tiêu đề banner" }, updateArtwork);
    }

    private void ChooseArtwork()
    {
        using var dialog = new OpenFileDialog { Filter = "Ảnh PNG hoặc JPG|*.png;*.jpg;*.jpeg", Title = "Chọn ảnh banner" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using var stream = File.OpenRead(dialog.FileName);
            if (stream.Length is 0 or > OverviewBannerView.MaxArtworkBytes)
                throw new InvalidDataException("Ảnh phải có dung lượng tối đa 5 MB.");

            var bytes = new byte[(int)stream.Length];
            stream.ReadExactly(bytes);
            var banner = ReadEditor();
            preview.SetContent(banner with { Title = banner.Title.Length > 0 ? banner.Title : "Tiêu đề banner", Artwork = bytes });
            artwork = bytes;
            RefreshPreview(updateArtwork: false);
            statusLabel.Text = "";
        }
        catch (InvalidDataException ex)
        {
            statusLabel.Text = ex.Message;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            statusLabel.Text = "Không đọc được ảnh. Hãy chọn tệp khác.";
        }
    }

    private void SaveBanner()
    {
        var banner = ReadEditor();
        if (banner.Title.Length == 0)
        {
            statusLabel.Text = "Nhập tiêu đề trước khi lưu.";
            titleBox.Focus();
            return;
        }

        if (banner.Destination != BannerDestination.None && banner.ActionText.Length == 0)
        {
            statusLabel.Text = "Nhập chữ trên nút hoặc chọn Không có nút.";
            actionBox.Focus();
            return;
        }

        RunStoreAction(() =>
        {
            bannerId = BannerStore.Save(banner);
            ReloadList(bannerId);
            statusLabel.Text = banner.IsPublished ? "Đã lưu và hiện trên Tổng quan." : "Đã lưu banner.";
        });
    }

    private void DeleteBanner()
    {
        if (bannerId == 0 || MessageBox.Show(this, "Xóa banner đang chọn?", "Banner",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        RunStoreAction(() =>
        {
            BannerStore.Delete(bannerId);
            bannerId = 0;
            deleteButton.Enabled = false;
            ReloadList(0);
            statusLabel.Text = "Đã xóa banner.";
        });
    }

    private void RunStoreAction(Action run)
    {
        try { run(); }
        catch (Exception ex) when (ex is SqlException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException)
        {
            Debug.WriteLine(ex);
            statusLabel.Text = ex is SqlException ? "Không truy cập được dữ liệu banner. Hãy thử lại." : ex.Message;
        }
    }
}
