using System.Text;

namespace websocket_studies.Models;

class CommandReader
{
  private readonly StringBuilder _sb = new StringBuilder();

  public Command? ExtractCommand(string line)
  {
    try
    {
      _sb.Append(line);
      if (_sb.ToString().Contains('\n'))
      {
        string[] command = FormatLine().Split(' ');
        var content = "";
        if (command.Length == 3)
        {
          content = command[2];
        }
        return new Command(command[0], int.Parse(command[1]), content);
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine("Outer: " + ex.Message);
    }
    return null;
  }

  private string FormatLine()
  {
    string[] substrings = _sb.ToString().Split('\n', 2); // MARK: substring[0] is suposed to be the whole command
    _sb.Clear();
    for (int i = 1; i < substrings.Length; i++)
    {
      _sb.Append(substrings[i]);
    }
    return substrings[0];
  }
}
