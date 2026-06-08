namespace VMTranslator.CodeWriter;

public class CodeWriter
{
    private readonly StreamWriter _writer;
    private readonly string _fileName;
    private int _labelCounter = 0;

    public CodeWriter(string outputFile)
    {
        _writer = new StreamWriter(outputFile);

        _fileName =
            Path.GetFileNameWithoutExtension(outputFile);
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

            case "static":
                WritePushStatic(index);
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

            case "static":
                WritePopStatic(index);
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

            case "and":
                WriteAnd();
                break;

            case "or":
                WriteOr();
                break;

            case "not":
                WriteNot();
                break;

            case "eq":
                WriteComparison("JEQ");
                break;

            case "gt":
                WriteComparison("JGT");
                break;

            case "lt":
                WriteComparison("JLT");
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
            _ => throw new Exception($"Segmento inválido")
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

        // Guarda o endereco base em R13 e aplica o deslocamento index.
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

        // Calcula o endereco final de destino em R13 antes de consumir o topo da pilha.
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

    private void WritePushStatic(int index)
    {
        WriteLine($"@{_fileName}.{index}");
        WriteLine("D=M");

        PushDToStack();
    }

    private void WritePopStatic(int index)
    {
        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");

        WriteLine($"@{_fileName}.{index}");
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

    private void WriteAnd()
    {
        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");

        WriteLine("A=A-1");
        WriteLine("M=D&M");
    }

    private void WriteOr()
    {
        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");

        WriteLine("A=A-1");
        WriteLine("M=D|M");
    }

    private void WriteNot()
    {
        WriteLine("@SP");
        WriteLine("A=M-1");
        WriteLine("M=!M");
    }

    private void WriteComparison(string jumpCommand)
    {
        // Labels unicos evitam colisao entre multiplas comparacoes no mesmo arquivo.
        string trueLabel = $"TRUE_{_labelCounter}";
        string endLabel = $"END_{_labelCounter}";

        _labelCounter++;

        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");

        WriteLine("A=A-1");
        WriteLine("D=M-D");

        WriteLine($"@{trueLabel}");
        WriteLine($"D;{jumpCommand}");

        WriteLine("@SP");
        WriteLine("A=M-1");
        WriteLine("M=0");

        WriteLine($"@{endLabel}");
        WriteLine("0;JMP");

        WriteLine($"({trueLabel})");

        WriteLine("@SP");
        WriteLine("A=M-1");
        WriteLine("M=-1");

        WriteLine($"({endLabel})");
    }

    public void Close()
    {
        _writer.Close();
    }
}