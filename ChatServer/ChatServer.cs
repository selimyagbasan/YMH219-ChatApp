using System.Net;
using System.Net.Sockets;
using ChatShared;

namespace ChatServerApp;

// TCP sunucusu. Tüm await işlemleri arayüz iş parçacığına döndüğü için
// olaylar formda doğrudan kullanılabilir.
public class ChatServer
{
    private TcpListener? _listener;
    private readonly List<ConnectedClient> _clients = new();
    private readonly HashSet<ChatConnection> _connections = new();

    public bool IsRunning => _listener is not null;
    public IReadOnlyList<ConnectedClient> Clients => _clients;

    public event Action<string>? MessageLogged;
    public event Action? ClientsChanged;

    public void Start(int port)
    {
        if (IsRunning) return;

        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start(); // port kullanımdaysa SocketException fırlatır
        _listener = listener;
        MessageLogged?.Invoke($"* Sunucu {port} portunda başlatıldı.");
        _ = AcceptLoopAsync(listener);
    }

    public void Stop()
    {
        if (_listener is null) return;

        _listener.Stop();
        _listener = null;
        foreach (var connection in _connections.ToList())
            connection.Dispose();
        _connections.Clear();
        _clients.Clear();
        ClientsChanged?.Invoke();
        MessageLogged?.Invoke("* Sunucu durduruldu.");
    }

    // Mesajı sunucu ekranında gösterir ve tüm istemcilere gönderir
    public async Task BroadcastAsync(string message)
    {
        MessageLogged?.Invoke(message);
        foreach (var client in _clients.ToList())
        {
            try
            {
                await client.Connection.SendLineAsync(message);
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException)
            {
                // Kopan istemci kendi okuma döngüsünde listeden çıkarılır
                client.Connection.Dispose();
            }
        }
    }

    private async Task AcceptLoopAsync(TcpListener listener)
    {
        try
        {
            while (_listener == listener)
            {
                TcpClient tcp = await listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(tcp);
            }
        }
        catch (Exception ex) when (ex is SocketException or ObjectDisposedException or InvalidOperationException)
        {
            if (_listener == listener)
            {
                MessageLogged?.Invoke($"* Sunucu hatası: {ex.Message}");
                Stop();
            }
        }
    }

    private async Task HandleClientAsync(TcpClient tcp)
    {
        ChatConnection? connection = null;
        ConnectedClient? client = null;
        try
        {
            connection = new ChatConnection(tcp);
            _connections.Add(connection);

            // İlk satır kullanıcı adıdır
            string? userName = (await connection.ReadLineAsync())?.Trim();
            if (string.IsNullOrEmpty(userName)) return;

            if (userName.Contains(':'))
            {
                await connection.SendLineAsync("HATA: Kullanıcı adında iki nokta kullanılamaz.");
                return;
            }

            // "Sunucu" adı, sunucu mesajlarıyla karışmaması için ayrılmıştır
            if (userName.Equals("Sunucu", StringComparison.OrdinalIgnoreCase) ||
                _clients.Any(c => c.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase)))
            {
                await connection.SendLineAsync("HATA: Bu kullanıcı adı kullanılıyor.");
                return;
            }

            client = new ConnectedClient(userName, connection);
            _clients.Add(client);
            await connection.SendLineAsync("OK");
            ClientsChanged?.Invoke();
            await BroadcastAsync($"* {userName} bağlandı.");

            string? line;
            while ((line = await connection.ReadLineAsync()) is not null)
                await BroadcastAsync($"{userName}: {line}");
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException or InvalidOperationException)
        {
            if (IsRunning) MessageLogged?.Invoke($"* Bağlantı hatası: {ex.Message}");
        }
        finally
        {
            if (connection is not null)
            {
                _connections.Remove(connection);
                connection.Dispose();
            }
            else
            {
                tcp.Close();
            }

            if (client is not null && _clients.Remove(client))
            {
                ClientsChanged?.Invoke();
                await BroadcastAsync($"* {client.UserName} ayrıldı.");
            }
        }
    }
}
