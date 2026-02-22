using System.Net.Sockets;
using System.Net;
using websocket_studies.Models;

namespace websocket_studies.Services;

public class ConnectionHandler
{
  static IEnumerable<Client> clients = [];

  public ConnectionHandler()
  {
    Console.WriteLine("ConnectionHandler");
  }

  public TcpListener InitializeTCPServer()
  {
    TcpListener server = new TcpListener(IPAddress.Parse("127.0.0.1"), 8080);
    server.Start();
    Console.WriteLine("Server has started on 127.0.0.1:8080.{0}Waiting for a connection…", Environment.NewLine);
    return server;
  }

  public async Task AcceptConnections(TcpListener server)
  {
    while (true)
    {
      TcpClient client = server.AcceptTcpClient();

      Console.WriteLine("A client connected.");

      var newClient = new Client(client);
      clients = clients.Append(newClient);
    }
  }
}
