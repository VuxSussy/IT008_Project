using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FlashcardsApp;

// Thẻ từ vựng lớn ở màn Tổng quan, vẽ như xấp thẻ giấy kẻ dòng: từ đứng trên vạch đỏ, phần còn lại nằm trên các dòng kẻ.
// Bấm vào thẻ (hoặc Enter, Space) để xem nghĩa, bấm lần nữa để giấu đi. Control chỉ hiện, không lưu kết quả học.
public class WordCard : ClickableControl
{
    private const int FirstRule = 104; // vạch đỏ dưới từ, tính từ mép trên của thẻ
    private const int RuleGap = 34;    // khoảng cách giữa hai dòng kẻ

    private string pronunciation = "";
    private string meaning = "";
    private string example = "";
    private string exampleTranslation = "";
    private bool answerVisible;

    // Text là từ tiếng Anh in lớn
    [DefaultValue("")]
    public string Pronunciation
    {
        get => pronunciation;
        set { pronunciation = value; Invalidate(); }
    }

    public WordCard()
    {
        Font = new Font("Segoe UI", 36F, FontStyle.Bold);
        Size = new Size(488, 256);
        AccessibleDescription = "Bấm để xem nghĩa";
    }

    public void ShowCard(Flashcard card)
    {
        pronunciation = card.Pronunciation;
        meaning = card.Meaning;
        example = card.Example;
        exampleTranslation = card.ExampleTranslation;
        answerVisible = false;
        Text = card.Word;
        Invalidate();
    }

    // Khi chưa có từ nào: thẻ chỉ ghi lời nhắn và không lật được
    public void ShowMessage(string title, string message)
    {
        pronunciation = message;
        meaning = example = exampleTranslation = "";
        answerVisible = false;
        Cursor = Cursors.Default;
        TabStop = false;
        Text = title;
        Invalidate();
    }

    public void Flip()
    {
        if (meaning.Length == 0) return;
        answerVisible = !answerVisible;
        Invalidate();
    }

    protected override void OnClick(EventArgs e)
    {
        Flip();
        base.OnClick(e);
    }

    // Thẻ to hơn cỡ gốc 496 x 232 thì chữ và dòng kẻ to theo, để không thành tờ giấy trống
    private float Zoom => Math.Clamp(Math.Min(Width / (float)base.Px(496), Height / (float)base.Px(232)), 1, 1.3f);

    private new int Px(float value) => base.Px(value * Zoom);

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? StudyTheme.Canvas);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Chừa mép để hai thẻ xoay phía sau không bị cắt góc
        var card = Rectangle.Inflate(ClientRectangle, -base.Px(8), -base.Px(12));
        DrawBackCard(g, card, -2.2f);
        DrawBackCard(g, card, 1.4f);

        using (var path = StudyTheme.RoundedRectangle(card, Px(6)))
        using (var fill = new SolidBrush(StudyTheme.Paper))
        using (var border = new Pen(StudyTheme.PaperEdge))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }

        DrawRules(g, card);
        DrawWord(g, card);

        if (answerVisible)
        {
            DrawLine(g, card, 0, meaning, 13F, FontStyle.Bold, StudyTheme.PaperInk);
            DrawLine(g, card, 1, example, 10.5F, FontStyle.Regular, StudyTheme.PaperInk);
            DrawLine(g, card, 2, exampleTranslation, 10.5F, FontStyle.Regular, StudyTheme.PaperNote);
        }
        else
        {
            DrawLine(g, card, 0, pronunciation, 12F, FontStyle.Regular, StudyTheme.PaperNote);
            if (meaning.Length > 0)
                DrawLine(g, card, 2, "Bấm vào thẻ để xem nghĩa", 10F, FontStyle.Regular, Hovered ? StudyTheme.PaperInk : StudyTheme.PaperNote);
        }

        DrawFocus(g, Rectangle.Inflate(card, -Px(5), -Px(5)));
    }

    // Thẻ nằm dưới, xoay lệch một chút quanh tâm
    private void DrawBackCard(Graphics g, Rectangle card, float angle)
    {
        var saved = g.Save();
        var centerX = card.X + card.Width / 2f;
        var centerY = card.Y + card.Height / 2f;
        g.TranslateTransform(centerX, centerY);
        g.RotateTransform(angle);
        g.TranslateTransform(-centerX, -centerY);

        using var path = StudyTheme.RoundedRectangle(card, Px(6));
        using var fill = new SolidBrush(StudyTheme.PaperBack);
        using var border = new Pen(StudyTheme.PaperEdge);
        g.FillPath(fill, path);
        g.DrawPath(border, path);
        g.Restore(saved);
    }

    private void DrawRules(Graphics g, Rectangle card)
    {
        g.SmoothingMode = SmoothingMode.None; // vạch ngang không cần làm mượt, để nét khỏi nhòe
        using (var redPen = new Pen(StudyTheme.PaperRedRule, Px(1)))
        {
            var y = card.Y + Px(FirstRule);
            g.DrawLine(redPen, card.X + 1, y, card.Right - 1, y);
        }

        using (var bluePen = new Pen(StudyTheme.PaperBlueRule, Px(1)))
        {
            for (var y = card.Y + Px(FirstRule + RuleGap); y < card.Bottom - Px(10); y += Px(RuleGap))
                g.DrawLine(bluePen, card.X + 1, y, card.Right - 1, y);
        }
        g.SmoothingMode = SmoothingMode.AntiAlias;
    }

    // Từ dài thì giảm cỡ chữ cho vừa một dòng
    private void DrawWord(Graphics g, Rectangle card)
    {
        const TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
            | TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis;
        var bounds = new Rectangle(card.X + Px(26), card.Y + Px(12), card.Width - Px(52), Px(FirstRule - 18));

        for (var size = Font.Size * Zoom; ; size -= 2)
        {
            using var font = new Font(Font.FontFamily, size, FontStyle.Bold);
            var width = TextRenderer.MeasureText(g, Text, font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding).Width;
            if (width > bounds.Width && size > 18 * Zoom) continue;

            TextRenderer.DrawText(g, Text, font, bounds, StudyTheme.PaperInk, flags);
            return;
        }
    }

    // Viết chữ lên dòng kẻ thứ index (0 là dòng ngay dưới vạch đỏ)
    private void DrawLine(Graphics g, Rectangle card, int index, string text, float size, FontStyle style, Color color)
    {
        using var font = new Font(Font.FontFamily, size * Zoom, style);
        var top = card.Y + Px(FirstRule + index * RuleGap);
        TextRenderer.DrawText(g, text, font, new Rectangle(card.X + Px(26), top, card.Width - Px(52), Px(RuleGap)), color,
            TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
            | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
