using System.Net.Sockets;
using System.Text;

namespace ChatShared;

// Sunucu ve istemcinin ortak kullandığı, satır tabanlı TCP bağlantısı
public sealed class ChatConnection : IDisposable
{
    private readonly TcpClient _tcp;
    private readonly StreamReader _reader;
    private readonly StreamWriter _writer;
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    public ChatConnection(TcpClient tcp)
    {
        _tcp = tcp;
        var encoding = new UTF8Encoding(false);
        NetworkStream stream = tcp.GetStream();
        _reader = new StreamReader(stream, encoding);
        _writer = new StreamWriter(stream, encoding) { AutoFlush = true };
    }

    public string RemoteAddress => _tcp.Client.RemoteEndPoint?.ToString() ?? "bilinmiyor";

    // Karşı taraf bağlantıyı kapatırsa null döner
    public async Task<string?> ReadLineAsync(CancellationToken token = default) =>
        await _reader.ReadLineAsync(token);

    public async Task SendLineAsync(string line)
    {
        // Aynı anda yalnızca bir yazma işlemi yapılır
        await _writeLock.WaitAsync();
        try
        {
            await _writer.WriteLineAsync(line);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public void Dispose() => _tcp.Close();
}
