namespace websocket_studies.Models;

struct Chat
{
  static int qtdChats = 0;

  public int id;
  private List<Client> members = [];

  public Chat()
  {
    id = qtdChats++;
  }

  public readonly void AddMember(Client client)
  {
    members.Add(client);
    foreach (Client member in members) Console.WriteLine($"{member.id} adicionado ao chat {id}!");
  }

  public void SendMessage(Client client, string content)
  {
    if (!members.Contains(client))
    {
      Console.WriteLine("Cliente não presente na sala");
      return;
    }
    Console.WriteLine($"Enviando mensagem: {content}");
    for (int i = 0; i < members.Count(); i++)
    {
      var currentClient = members.ElementAt(i);
      if (currentClient.id == client.id) continue;
      Console.Write($"Enviando para {currentClient.id} {content}");
      Task.Run(() => currentClient.SendMessage(content));
    }
  }
}

class ChatRoomManager
{
  private List<Chat> chats = [];

  private ChatRoomManager() { }

  private static ChatRoomManager? _instance;

  public static ChatRoomManager GetInstance()
  {
    if (_instance == null)
    {
      _instance = new ChatRoomManager();
    }
    return _instance;
  }

  public void AddMember(Client client, int chatId)
  {
    if (chatId > chats.Count || chats.Count == 0)
    {
      var newChat = new Chat();
      newChat.AddMember(client);
      chats.Add(newChat);
    }
    else
    {
      chats.ElementAt(chatId - 1).AddMember(client);
    }
    Console.WriteLine($"Added member {client.id} to chat {chatId - 1}");
  }

  public void SendMessage(Client client, int chatId, string content)
  {
    if (chatId > chats.Count) return;

    chats.ElementAt(chatId - 1).SendMessage(client, content);
  }
}
