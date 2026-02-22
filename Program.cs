using websocket_studies.Services;

class Server
{
  private readonly static ConnectionHandler _ch = new();

  public static async Task Main()
  {
    var tcpListener = _ch.InitializeTCPServer();
    await _ch.AcceptConnections(tcpListener);
  }
}

