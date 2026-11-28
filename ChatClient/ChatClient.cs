using System.Net.Sockets;
using ChatShared;

namespace ChatClientApp;

// Sunucuya bağlanan TCP istemcisi
public class ChatClient
{
    private ChatConnection? _connection;

    public bool IsConnected => _connection is not null;

    public event Action<string>? MessageReceived;
    public event Action<string>? Disconnected;

    public async Task ConnectAsync(string host, int port, string userName)
    {
        var tcp = new TcpClient();
        ChatConnection? connection = null;
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await tcp.ConnectAsync(host, port, timeout.Token);

            connection = new ChatConnection(tcp);
            await connection.SendLineAsync(userName);

            string? reply = await connection.ReadLineAsync(timeout.Token);
            if (reply != "OK")
                throw new InvalidOperationException(reply ?? "Sunucu bağlantıyı kapattı.");
        }
        catch
        {
            tcp.Close();
            throw;
        }

        _connection = connection;
        _ = ReceiveLoopAsync(connection);
    }

    public async Task SendAsync(string message)
    {
        if (_connection is null)
            throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");

        await _connection.SendLineAsync(message);
    }

    public void Disconnect() => Close("Bağlantı kesildi.");

    private async Task ReceiveLoopAsync(ChatConnection connection)
    {
        string reason = "Sunucu bağlantıyı kapattı.";
        try
        {
            string? line;
            while ((line = await connection.ReadLineAsync()) is not null)
                MessageReceived?.Invoke(line);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException)
        {
            reason = $"Bağlantı koptu: {ex.Message}";
        }

        // Kullanıcı kendisi kestiyse veya yeni bağlantı kurulduysa tekrar bildirme
        if (_connection == connection) Close(reason);
    }

    private void Close(string reason)
    {
        if (_connection is null) return;

        ChatConnection connection = _connection;
        _connection = null;
        connection.Dispose();
        Disconnected?.Invoke(reason);
    }
}
