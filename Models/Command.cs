namespace websocket_studies.Models;

enum CommandCases
{
  Join,
  Leave,
  Message
}

struct Command
{
  public CommandCases command;
  public int destination;
  public string? content;

  public Command(string _command, int destination, string? content)
  {
    try
    {
      command = (CommandCases)Enum.Parse(typeof(CommandCases), _command);
    }
    catch (Exception e)
    {
      throw new Exception("CommandNotFound", e);
    }
    this.destination = destination;
    this.content = content;
  }

  public void ExecuteCommand(Client client)
  {
    ChatRoomManager cm = ChatRoomManager.GetInstance();
    switch (command)
    {
      case CommandCases.Join:
        cm.AddMember(client, destination);
        break;
      case CommandCases.Leave:
        Console.WriteLine("Leave");
        break;
      case CommandCases.Message:
        if (content != null) cm.SendMessage(client, destination, content);
        break;
      default:
        Console.WriteLine("Comando Desconhecido...");
        break;
    }
  }
}
