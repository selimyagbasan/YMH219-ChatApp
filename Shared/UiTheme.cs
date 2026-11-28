namespace ChatShared;

// Sunucu ve istemci arayüzünün ortak renkleri ve kontrolleri
public static class UiTheme
{
    public static readonly Color Header = Color.FromArgb(31, 41, 55);
    public static readonly Color Background = Color.FromArgb(243, 244, 246);
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Muted = Color.FromArgb(107, 114, 128);
    private static readonly Color Disabled = Color.FromArgb(156, 163, 175);

    public static Button CreateButton(string text, Color color)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(120, 38),
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = color,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 10, 0, 0)
        };
        button.FlatAppearance.BorderSize = 0;
        // Pasif düğmeler gri görünür
        button.EnabledChanged += (_, _) => button.BackColor = button.Enabled ? color : Disabled;
        return button;
    }

    public static Label CreateStatusLabel() => new()
    {
        Height = 40, Anchor = AnchorStyles.Left | AnchorStyles.Right,
        TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.White,
        Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Margin = new Padding(0, 0, 0, 8)
    };

    public static Label CreateSectionTitle(string text) => new()
    {
        Text = text, AutoSize = true, Anchor = AnchorStyles.Left,
        Font = new Font("Segoe UI", 12, FontStyle.Bold), Margin = new Padding(12, 12, 12, 8)
    };

    // Alt kısımdaki mesaj yazma alanı
    public static Control CreateSendBar(TextBox input, Button button)
    {
        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2,
            BackColor = Background, Padding = new Padding(12, 10, 12, 10), Margin = Padding.Empty
        };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        input.Font = new Font("Segoe UI", 12);
        button.Anchor = AnchorStyles.None;
        button.Margin = new Padding(10, 0, 0, 0);
        bar.Controls.Add(input, 0, 0);
        bar.Controls.Add(button, 1, 0);
        return bar;
    }

    // Solda ayar paneli, sağda içerik alanı bulunan ana düzen
    public static TableLayoutPanel CreateMainLayout(Control sidebar, Control content)
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(sidebar, 0, 0);
        layout.Controls.Add(content, 1, 0);
        return layout;
    }

    public static void SetStatus(Label label, string text, Color color)
    {
        label.Text = text;
        label.BackColor = color;
    }
}
