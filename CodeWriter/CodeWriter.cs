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

           case "temp":
               WritePushTemp(index);
               break;

            case "pointer":
                WritePushPointer(index);
               break;

            default:
                throw new Exception($"Segmento push não suportado: {segment}");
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

            case "temp":
                WritePopTemp(index);
                break;

            case "pointer":
                WritePopPointer(index);
                break;

            default:
                throw new Exception($"Segmento pop não suportado: {segment}");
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

            default:
                throw new Exception($"Operação não suportada: {command}");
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
            _ => throw new Exception($"Segmento inválido: {segment}")
        };
    }

    private void PushDToStack()
    {
        WriteLine("@SP");
        WriteLine("A=M");
        WriteLine("M=D");

        WriteLine("@SP");
        WriteLine("M=M+1");
    }

    private void WritePushConstant(int value)
    {
        WriteLine($"@{value}");
        WriteLine("D=A");

        PushDToStack();
    }

    private void WritePushSegment(string segment, int index)
    {
        string baseAddress = GetBaseAddress(segment);

        WriteLine($"@{baseAddress}");
        WriteLine("D=M");

        WriteLine("@R13");
        WriteLine("M=D");

        for (int i = 0; i < index; i++)
        {
            WriteLine("@R13");
            WriteLine("M=M+1");
        }

        WriteLine("@R13");
        WriteLine("A=M");
        WriteLine("D=M");

        PushDToStack();
    }

    private void WritePopSegment(string segment, int index)
    {
        string baseAddress = GetBaseAddress(segment);

        WriteLine($"@{baseAddress}");
        WriteLine("D=M");

        WriteLine("@R13");
        WriteLine("M=D");

        for (int i = 0; i < index; i++)
        {
            WriteLine("@R13");
            WriteLine("M=M+1");
        }

        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");

        WriteLine("@R13");
        WriteLine("A=M");
        WriteLine("M=D");
    }

    private void WritePushTemp(int index)
    {
        int address = 5 + index;

        WriteLine($"@{address}");
        WriteLine("D=M");

        PushDToStack();
    }

    private void WritePopTemp(int index)
    {
        int address = 5 + index;

        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");

        WriteLine($"@{address}");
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

    private void WritePushPointer(int index)
    {
        string register = index switch
        {
            0 => "THIS",
            1 => "THAT",
            _ => throw new Exception("Pointer inválido")
        };

        WriteLine($"@{register}");
        WriteLine("D=M");

        PushDToStack();
    }

    private void WritePopPointer(int index)
    {
       string register = index switch
           {
                0 => "THIS",
                1 => "THAT",
             _ => throw new Exception("Pointer inválido")
            };

            WriteLine("@SP");
            WriteLine("AM=M-1");
            WriteLine("D=M");

            WriteLine($"@{register}");
            WriteLine("M=D");
        }
    public void Close()
    {
        _writer.Close();
    }
}