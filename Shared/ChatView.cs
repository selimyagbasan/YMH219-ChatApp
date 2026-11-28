using System.Drawing.Drawing2D;

namespace ChatShared;

// Giden mesaj sağda, gelen mesaj solda, sistem bildirimi ortada gösterilir
public enum MessageKind { Outgoing, Incoming, System }

// Mesajları gönderen ve saat bilgisiyle sohbet balonu olarak çizer
public sealed class ChatView : ScrollableControl
{
    private const int Space = 10;

    private const TextFormatFlags Flags =
        TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;

    private sealed class Bubble
    {
        public required string Title { get; init; }
        public required string Text { get; init; }
        public required MessageKind Kind { get; init; }
        public Rectangle Bounds { get; set; }
        public int TitleHeight { get; set; }
    }

    private readonly List<Bubble> _bubbles = new();
    private readonly Font _textFont = new("Segoe UI", 10.5f);
    private readonly Font _titleFont = new("Segoe UI", 8.5f, FontStyle.Bold);
    private bool _arranging;

    public ChatView()
    {
        Dock = DockStyle.Fill;
        AutoScroll = true;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public void AddMessage(string sender, string text, MessageKind kind)
    {
        string time = DateTime.Now.ToString("HH:mm:ss");
        _bubbles.Add(new Bubble
        {
            Title = kind == MessageKind.System ? time : $"{sender}  •  {time}",
            Text = text,
            Kind = kind
        });
        Arrange();
        // En son mesaja kaydır
        AutoScrollPosition = new Point(0, AutoScrollMinSize.Height);
        Invalidate();
    }

    // Balonların boyutunu ve konumunu pencere genişliğine göre hesaplar
    private void Arrange()
    {
        if (_arranging || ClientSize.Width <= 0) return;
        _arranging = true;

        int width = ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
        int maxTextWidth = Math.Max(120, width * 7 / 10);
        int y = Space;

        foreach (var bubble in _bubbles)
        {
            var limit = new Size(maxTextWidth, int.MaxValue);
            Size title = TextRenderer.MeasureText(bubble.Title, _titleFont, limit, Flags);
            Size text = TextRenderer.MeasureText(bubble.Text, _textFont, limit, Flags);

            int bubbleWidth = Math.Max(title.Width, text.Width) + 2 * Space;
            int bubbleHeight = title.Height + text.Height + 2 * Space;
            int x = bubble.Kind switch
            {
                MessageKind.Outgoing => width - bubbleWidth - Space,
                MessageKind.Incoming => Space,
                _ => Math.Max(Space, (width - bubbleWidth) / 2)
            };

            bubble.TitleHeight = title.Height;
            bubble.Bounds = new Rectangle(x, y, bubbleWidth, bubbleHeight);
            y += bubbleHeight + Space;
        }

        AutoScrollMinSize = new Size(0, y);
        _arranging = false;
    }

    protected override void OnClientSizeChanged(EventArgs e)
    {
        base.OnClientSizeChanged(e);
        if (_bubbles is not null) Arrange();
    }

    protected override void OnScroll(ScrollEventArgs se)
    {
        base.OnScroll(se);
        Invalidate();
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (var bubble in _bubbles)
        {
            Rectangle area = bubble.Bounds;
            area.Offset(0, AutoScrollPosition.Y);
            if (!area.IntersectsWith(ClientRectangle)) continue;

            (Color back, Color fore, Color titleColor) = bubble.Kind switch
            {
                MessageKind.Outgoing => (UiTheme.Primary, Color.White, Color.FromArgb(219, 234, 254)),
                MessageKind.Incoming => (UiTheme.Background, Color.Black, UiTheme.Primary),
                _ => (Color.FromArgb(254, 249, 195), Color.FromArgb(66, 52, 10), UiTheme.Muted)
            };

            using (var brush = new SolidBrush(back))
            using (var path = CreateRoundedPath(area, 14))
                e.Graphics.FillPath(brush, path);

            int innerWidth = area.Width - 2 * Space;
            var titleArea = new Rectangle(area.X + Space, area.Y + Space, innerWidth, bubble.TitleHeight);
            var textArea = new Rectangle(area.X + Space, titleArea.Bottom, innerWidth,
                area.Bottom - Space - titleArea.Bottom);
            TextRenderer.DrawText(e.Graphics, bubble.Title, _titleFont, titleArea, titleColor, Flags);
            TextRenderer.DrawText(e.Graphics, bubble.Text, _textFont, textArea, fore, Flags);
        }
    }

    private static GraphicsPath CreateRoundedPath(Rectangle area, int diameter)
    {
        var path = new GraphicsPath();
        path.AddArc(area.X, area.Y, diameter, diameter, 180, 90);
        path.AddArc(area.Right - diameter, area.Y, diameter, diameter, 270, 90);
        path.AddArc(area.Right - diameter, area.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(area.X, area.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _textFont.Dispose();
            _titleFont.Dispose();
        }
        base.Dispose(disposing);
    }
}
