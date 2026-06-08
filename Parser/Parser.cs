namespace VMTranslator.Parser;

public class Parser
{
    private readonly List<string> _commands;
    private int _currentIndex = -1;

    public string CurrentCommand { get; private set; } = string.Empty;

    public Parser(string filePath)
    {
        _commands = File.ReadAllLines(filePath)
            .Select(line =>
            {
                // Remove comentarios inline para processar apenas os tokens VM.
                int commentIndex = line.IndexOf("//");

                if (commentIndex >= 0)
                    line = line[..commentIndex];

                return line.Trim();
            })
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();
    }

    public bool HasMoreCommands()
    {
        return _currentIndex + 1 < _commands.Count;
    }

    public void Advance()
    {
        _currentIndex++;
        CurrentCommand = _commands[_currentIndex];
    }

    public CommandType GetCommandType()
    {
        string command = CurrentCommand.Split()[0];

        return command switch
        {
            "push" => CommandType.C_PUSH,
            "pop" => CommandType.C_POP,
            _ => CommandType.C_ARITHMETIC
        };
    }

    public string Arg1()
    {
        string[] parts = CurrentCommand.Split();

        if (GetCommandType() == CommandType.C_ARITHMETIC)
            return parts[0];

        return parts[1];
    }

    public int Arg2()
    {
        return int.Parse(CurrentCommand.Split()[2]);
    }
}