using ChatShared;

namespace ChatServerApp;

// Sunucuya bağlı bir istemcinin temel bilgileri
public class ConnectedClient
{
    public string UserName { get; }
    public ChatConnection Connection { get; }
    public DateTime ConnectedAt { get; } = DateTime.Now;

    public ConnectedClient(string userName, ChatConnection connection)
    {
        UserName = userName;
        Connection = connection;
    }
}
