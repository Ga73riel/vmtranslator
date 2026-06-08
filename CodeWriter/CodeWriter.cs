namespace VMTranslator.CodeWriter;

public class CodeWriter
{
    private readonly StreamWriter _writer;

    public CodeWriter(string outputFile)
    {
        _writer = new StreamWriter(outputFile);
    }

    private void WriteLine(string line)
    {
        _writer.WriteLine(line);
    }

    public void WritePush(string segment, int index)
    {
        if (segment == "constant")
        {
            WritePushConstant(index);
        }
    }

    private void WritePushConstant(int value)
    {
        WriteLine($"@{value}");
        WriteLine("D=A");

        WriteLine("@SP");
        WriteLine("A=M");
        WriteLine("M=D");

        WriteLine("@SP");
        WriteLine("M=M+1");
    }

    public void Close()
    {
        _writer.Close();
    }
}