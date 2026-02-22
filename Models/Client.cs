using System.Net.Sockets;
using System.Text;

namespace websocket_studies.Models;

public class Client
{
  static int qtdClients = 0;
  private readonly TcpClient _client;
  public readonly int id;
  private readonly CommandReader _cr = new CommandReader();
  private readonly NetworkStream _stream;

  public Client(TcpClient client)
  {
    _client = client;
    qtdClients++;
    id = qtdClients;
    _stream = client.GetStream();
    Task.Run(() => ReadCommands());
  }

  public async Task ReadCommands()
  {
    // Enter to an infinite cycle to be able to handle every change in stream
    NetworkStream stream = _client.GetStream();
    while (true)
    {
      while (!stream.DataAvailable) ;

      byte[] bytes = new byte[_client.Available];

      int qtd = stream.Read(bytes, 0, bytes.Length);
      Console.WriteLine();
      Console.WriteLine(id);
      if (qtd > 0)
      {
        string buffer = Encoding.UTF8.GetString(bytes);
        Command? command = _cr.ExtractCommand(buffer);
        if (command != null)
        {
          command.Value.ExecuteCommand(this);
        }
      }
    }
  }

  public async Task SendMessage(string content)
  {
    byte[] bytes = Encoding.UTF8.GetBytes(content);
    await _stream.WriteAsync(bytes);
  }
}
