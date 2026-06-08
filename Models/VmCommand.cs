using VMTranslator.Parser;

namespace VMTranslator.Models;

public class VmCommand
{
    public string Raw { get; set; } = "";
    public CommandType Type { get; set; }

    public string Arg1 { get; set; } = "";
    public int Arg2 { get; set; }
}