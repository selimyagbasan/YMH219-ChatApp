using System.Net;
using System.Net.Sockets;
using ChatShared;

namespace ChatServerApp;

public class ServerForm : Form
{
    private readonly ChatServer _server = new();

    private readonly NumericUpDown _portInput = new() { Minimum = 1024, Maximum = 65535, Value = 5000 };
    private readonly Button _startButton = UiTheme.CreateButton("Sunucuyu Başlat", UiTheme.Success);
    private readonly Button _stopButton = UiTheme.CreateButton("Sunucuyu Durdur", UiTheme.Danger);
    private readonly Label _statusLabel = UiTheme.CreateStatusLabel();
    private readonly TextBox _addressBox = new() { ReadOnly = true, Multiline = true, Height = 70, ScrollBars = ScrollBars.Vertical };
    private readonly Label _clientsTitle = UiTheme.CreateSectionTitle("Bağlı İstemciler");
    private readonly ListView _clientList = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true, BorderStyle = BorderStyle.None };
    private readonly ChatView _chatView = new();
    private readonly TextBox _messageInput = new() { MaxLength = 500, PlaceholderText = "Tüm istemcilere mesaj yazın..." };
    private readonly Button _sendButton = UiTheme.CreateButton("Mesaj Gönder", UiTheme.Primary);

    public ServerForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Chat Sunucusu";
        ClientSize = new Size(920, 640);
        MinimumSize = new Size(760, 560);
        StartPosition = FormStartPosition.Manual;
        // İstemci penceresiyle üst üste gelmemesi için sol tarafta açılır
        Location = new Point(20, 40);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9.5f);

        var sidebar = new Sidebar("Chat Sunucusu");
        sidebar.AddRow(_statusLabel);
        sidebar.AddField("Port", _portInput);
        sidebar.AddRow(_startButton);
        sidebar.AddRow(_stopButton);
        sidebar.AddSpacer();
        sidebar.AddField("Bu bilgisayarın yerel IP adresi", _addressBox);

        _clientList.Columns.Add("Kullanıcı adı", 180);
        _clientList.Columns.Add("IP adresi ve port", 230);
        _clientList.Columns.Add("Bağlanma saati", 150);

        var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Margin = Padding.Empty };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 32));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 68));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.Controls.Add(_clientsTitle, 0, 0);
        content.Controls.Add(_clientList, 0, 1);
        content.Controls.Add(UiTheme.CreateSectionTitle("Mesajlar"), 0, 2);
        content.Controls.Add(_chatView, 0, 3);
        content.Controls.Add(UiTheme.CreateSendBar(_messageInput, _sendButton), 0, 4);

        Controls.Add(UiTheme.CreateMainLayout(sidebar, content));
        AcceptButton = _sendButton;
        ResumeLayout(false);
        PerformLayout();

        _server.MessageLogged += ShowMessage;
        _server.ClientsChanged += RefreshClients;
        _startButton.Click += (_, _) => StartServer();
        _stopButton.Click += (_, _) => { _server.Stop(); UpdateStatus(); };
        _sendButton.Click += async (_, _) => await SendMessageAsync();
        FormClosing += (_, _) => _server.Stop();
        // Pencere açıldığında sunucu otomatik olarak dinlemeye başlar
        Shown += (_, _) => StartServer();

        _addressBox.Text = FindLocalAddresses();
        RefreshClients();
        UpdateStatus();
    }

    // Aynı yerel ağdaki istemcilerin yazacağı adresler
    private static string FindLocalAddresses()
    {
        try
        {
            var addresses = Dns.GetHostAddresses(Dns.GetHostName())
                .Where(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
                .Select(a => a.ToString())
                .ToList();
            return addresses.Count > 0 ? string.Join(Environment.NewLine, addresses) : "Ağ adresi bulunamadı";
        }
        catch (SocketException)
        {
            return "Ağ adresi alınamadı";
        }
    }

    private void StartServer()
    {
        try
        {
            _server.Start((int)_portInput.Value);
        }
        catch (SocketException ex)
        {
            MessageBox.Show(this, $"Sunucu başlatılamadı. Port başka bir program tarafından kullanılıyor olabilir.\n\n{ex.Message}",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        UpdateStatus();
    }

    private async Task SendMessageAsync()
    {
        string text = _messageInput.Text.Trim();
        if (!_server.IsRunning || text.Length == 0) return;

        _messageInput.Clear();
        await _server.BroadcastAsync($"Sunucu: {text}");
    }

    private void ShowMessage(string message)
    {
        if (IsDisposed || Disposing) return;

        if (message.StartsWith("* "))
        {
            _chatView.AddMessage("", message[2..], MessageKind.System);
            return;
        }

        // Mesaj biçimi: "gönderen: metin"
        string[] parts = message.Split(": ", 2);
        bool own = parts[0] == "Sunucu";
        _chatView.AddMessage(own ? "Sunucu (siz)" : parts[0], parts[^1],
            own ? MessageKind.Outgoing : MessageKind.Incoming);
    }

    private void RefreshClients()
    {
        if (IsDisposed || Disposing) return;

        _clientList.Items.Clear();
        foreach (var client in _server.Clients)
        {
            _clientList.Items.Add(new ListViewItem(new[]
            {
                client.UserName,
                client.Connection.RemoteAddress,
                client.ConnectedAt.ToString("HH:mm:ss")
            }));
        }
        _clientsTitle.Text = $"Bağlı İstemciler ({_server.Clients.Count})";
    }

    private void UpdateStatus()
    {
        bool running = _server.IsRunning;
        UiTheme.SetStatus(_statusLabel,
            running ? $"● Çalışıyor (port {_portInput.Value})" : "■ Kapalı",
            running ? UiTheme.Success : UiTheme.Muted);
        _startButton.Enabled = _portInput.Enabled = !running;
        _stopButton.Enabled = _sendButton.Enabled = _messageInput.Enabled = running;
    }
}
