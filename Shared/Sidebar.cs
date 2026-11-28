namespace ChatShared;

// Bağlantı ayarlarının alt alta dizildiği koyu renkli sol panel
public sealed class Sidebar : TableLayoutPanel
{
    public Sidebar(string title)
    {
        Dock = DockStyle.Fill;
        ColumnCount = 1;
        RowCount = 0;
        Margin = Padding.Empty;
        Padding = new Padding(16);
        BackColor = UiTheme.Header;
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(new Label
        {
            Text = title, AutoSize = true, ForeColor = Color.White,
            Font = new Font("Segoe UI", 15, FontStyle.Bold), Margin = new Padding(0, 0, 0, 16)
        });
    }

    public void AddRow(Control control)
    {
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(control, 0, RowCount);
        RowCount++;
    }

    public void AddField(string caption, Control input)
    {
        AddRow(new Label
        {
            Text = caption, AutoSize = true, ForeColor = Color.FromArgb(209, 213, 219),
            Margin = new Padding(0, 8, 0, 3)
        });
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        input.Margin = new Padding(0, 0, 0, 4);
        AddRow(input);
    }

    // Kalan boşluğu doldurur; sonrasında eklenenler panelin altında kalır
    public void AddSpacer()
    {
        RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(new Panel { Height = 0 }, 0, RowCount);
        RowCount++;
    }
}
