using System;
using System.Collections.Generic;
using System.Linq;

namespace VMTranslator.Parser;

public class Parser
{
    private readonly List<string> _commands;
    private int _currentIndex = -1;

    public string CurrentCommand { get; private set; } = "";

    public Parser(string file)
    {
        _commands = File.ReadAllLines(file)
            .Select(line =>
            {
                int comment = line.IndexOf("//");

                if (comment >= 0)
                    line = line[..comment];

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

    public CommandType CommandType()
    {
        var command = CurrentCommand.Split()[0];

        return command switch
        {
            "push" => CommandType.C_PUSH,
            "pop" => CommandType.C_POP,
            _ => CommandType.C_ARITHMETIC
        };
    }

    public string Arg1()
    {
        var parts = CurrentCommand.Split();

        if (CommandType() == CommandType.C_ARITHMETIC)
            return parts[0];

        return parts[1];
    }

    public int Arg2()
    {
        return int.Parse(CurrentCommand.Split()[2]);
    }
}