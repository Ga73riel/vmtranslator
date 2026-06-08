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
        switch (segment)
        {
            case "constant":
                WritePushConstant(index);
                break;

            case "local":
            case "argument":
            case "this":
            case "that":
                WritePushSegment(segment, index);
                break;
        }
    }

    public void WritePop(string segment, int index)
    {
        switch (segment)
        {
            case "local":
            case "argument":
            case "this":
            case "that":
                WritePopSegment(segment, index);
                break;
        }
    }

    public void WriteArithmetic(string command)
    {
        switch (command)
        {
            case "add":
                WriteAdd();
                break;

            case "sub":
                WriteSub();
                break;

            case "neg":
                WriteNeg();
                break;
        }
    }

    private string GetBaseAddress(string segment)
    {
        return segment switch
        {
            "local" => "LCL",
            "argument" => "ARG",
            "this" => "THIS",
            "that" => "THAT",
            _ => throw new Exception()
        };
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

    private void WritePushSegment(string segment, int index)
    {
        string baseAddress = GetBaseAddress(segment);

        WriteLine($"@{index}");
        WriteLine("D=A");

        WriteLine($"@{baseAddress}");
        WriteLine("A=M");
        WriteLine("D=A+D");

        WriteLine("@R13");
        WriteLine("M=D");

        WriteLine("@R13");
        WriteLine("A=M");
        WriteLine("D=M");

        WriteLine("@SP");
        WriteLine("A=M");
        WriteLine("M=D");

        WriteLine("@SP");
        WriteLine("M=M+1");
    }

    private void WritePopSegment(string segment, int index)
    {
        string baseAddress = GetBaseAddress(segment);

        WriteLine($"@{index}");
        WriteLine("D=A");

        WriteLine($"@{baseAddress}");
        WriteLine("D=M+D");

        WriteLine("@R13");
        WriteLine("M=D");

        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");

        WriteLine("@R13");
        WriteLine("A=M");
        WriteLine("M=D");
    }

    private void WriteAdd()
    {
        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");

        WriteLine("A=A-1");
        WriteLine("M=M+D");
    }

    private void WriteSub()
    {
        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");

        WriteLine("A=A-1");
        WriteLine("M=M-D");
    }

    private void WriteNeg()
    {
        WriteLine("@SP");
        WriteLine("A=M-1");
        WriteLine("M=-M");
    }

    public void Close()
    {
        _writer.Close();
    }
}