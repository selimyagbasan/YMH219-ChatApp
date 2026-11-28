using System.Net.Sockets;
using ChatShared;

namespace ChatClientApp;

public class ClientForm : Form
{
    private readonly ChatClient _client = new();
    private string _userName = "";

    private readonly TextBox _hostInput = new() { Text = "127.0.0.1" };
    private readonly NumericUpDown _portInput = new() { Minimum = 1024, Maximum = 65535, Value = 5000 };
    private readonly TextBox _nameInput = new() { MaxLength = 20, PlaceholderText = "Adınızı yazın" };
    private readonly Button _connectButton = UiTheme.CreateButton("Bağlan", UiTheme.Success);
    private readonly Button _disconnectButton = UiTheme.CreateButton("Bağlantıyı Kes", UiTheme.Danger);
    private readonly Label _statusLabel = UiTheme.CreateStatusLabel();
    private readonly Label _chatTitle = UiTheme.CreateSectionTitle("Sohbet");
    private readonly ChatView _chatView = new();
    private readonly TextBox _messageInput = new() { MaxLength = 500, PlaceholderText = "Mesajınızı yazıp Enter'a basın..." };
    private readonly Button _sendButton = UiTheme.CreateButton("Mesaj Gönder", UiTheme.Primary);

    public ClientForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Chat İstemcisi";
        ClientSize = new Size(860, 640);
        MinimumSize = new Size(700, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9.5f);

        var sidebar = new Sidebar("Chat İstemcisi");
        sidebar.AddRow(_statusLabel);
        sidebar.AddField("Kullanıcı adı", _nameInput);
        sidebar.AddField("Sunucu adresi", _hostInput);
        sidebar.AddField("Port", _portInput);
        sidebar.AddRow(_connectButton);
        sidebar.AddRow(_disconnectButton);
        sidebar.AddSpacer();

        var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.Controls.Add(_chatTitle, 0, 0);
        content.Controls.Add(_chatView, 0, 1);
        content.Controls.Add(UiTheme.CreateSendBar(_messageInput, _sendButton), 0, 2);

        Controls.Add(UiTheme.CreateMainLayout(sidebar, content));
        ResumeLayout(false);
        PerformLayout();

        _connectButton.Click += async (_, _) => await ConnectAsync();
        _disconnectButton.Click += (_, _) => _client.Disconnect();
        _sendButton.Click += async (_, _) => await SendMessageAsync();
        _client.MessageReceived += ShowMessage;
        _client.Disconnected += OnDisconnected;
        FormClosing += (_, _) => _client.Disconnect();
        Shown += (_, _) => _nameInput.Focus();

        SetConnectedState(false, "■ Bağlı değil");
    }

    private async Task ConnectAsync()
    {
        string host = _hostInput.Text.Trim();
        string name = _nameInput.Text.Trim();
        if (host.Length == 0 || name.Length == 0)
        {
            ShowError("Sunucu adresi ve kullanıcı adı boş olamaz.");
            return;
        }
        if (name.Contains(':'))
        {
            ShowError("Kullanıcı adında iki nokta (:) kullanılamaz.");
            return;
        }

        _userName = name;
        _connectButton.Enabled = false;
        UiTheme.SetStatus(_statusLabel, "Bağlanılıyor...", UiTheme.Primary);
        try
        {
            await _client.ConnectAsync(host, (int)_portInput.Value, name);
            if (_client.IsConnected)
            {
                SetConnectedState(true, $"● Bağlı: {name}");
                _messageInput.Focus();
            }
        }
        catch (Exception ex) when (ex is SocketException or IOException or OperationCanceledException or InvalidOperationException)
        {
            SetConnectedState(false, "■ Bağlantı kurulamadı");
            string detail = ex is OperationCanceledException ? "Bağlantı zaman aşımına uğradı." : ex.Message;
            ShowError($"Bağlantı kurulamadı:\n{detail}");
        }
    }

    private async Task SendMessageAsync()
    {
        string text = _messageInput.Text.Trim();
        if (!_client.IsConnected || text.Length == 0) return;

        try
        {
            await _client.SendAsync(text);
            _messageInput.Clear();
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException)
        {
            ShowError($"Mesaj gönderilemedi:\n{ex.Message}");
        }
    }

    // Sunucudan gelen satırı ayrıştırıp uygun balon türüyle gösterir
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
        bool own = parts[0] == _userName;
        _chatView.AddMessage(own ? $"{_userName} (siz)" : parts[0], parts[^1],
            own ? MessageKind.Outgoing : MessageKind.Incoming);
    }

    private void OnDisconnected(string reason)
    {
        if (IsDisposed || Disposing) return;
        ShowMessage($"* {reason}");
        SetConnectedState(false, "■ Bağlı değil");
    }

    private void SetConnectedState(bool connected, string status)
    {
        UiTheme.SetStatus(_statusLabel, status, connected ? UiTheme.Success : UiTheme.Muted);
        _chatTitle.Text = connected ? $"Sohbet  •  {_hostInput.Text.Trim()}:{_portInput.Value}" : "Sohbet";
        _connectButton.Enabled = _hostInput.Enabled = _portInput.Enabled = _nameInput.Enabled = !connected;
        _disconnectButton.Enabled = _sendButton.Enabled = _messageInput.Enabled = connected;
        // Enter tuşu duruma göre bağlanır veya mesaj gönderir
        AcceptButton = connected ? _sendButton : _connectButton;
    }

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
