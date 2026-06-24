namespace VMTranslator.CodeWriter;

public class CodeWriter
{
    private readonly StreamWriter _writer;

    private string _fileName = "";
    private string _currentFunction = "";
    private int _labelCounter = 0;
    private int _returnCounter = 0;

    public CodeWriter(string outputFile, bool writeBootstrap)
    {
        _writer = new StreamWriter(outputFile);

        if (writeBootstrap)
        {
            WriteInit();
        }
    }

    public void SetFileName(string fileName)
    {
        _fileName = Path.GetFileNameWithoutExtension(fileName);
    }

    private void WriteLine(string line)
    {
        _writer.WriteLine(line);
    }

    private void PushDToStack()
    {
        WriteLine("@SP");
        WriteLine("A=M");
        WriteLine("M=D");
        WriteLine("@SP");
        WriteLine("M=M+1");
    }

    private void PopStackToD()
    {
        WriteLine("@SP");
        WriteLine("AM=M-1");
        WriteLine("D=M");
    }

    public void WriteInit()
    {
        WriteLine("// bootstrap");
        WriteLine("@256");
        WriteLine("D=A");
        WriteLine("@SP");
        WriteLine("M=D");

        WriteCall("Sys.init", 0);
    }

    public void WritePush(string segment, int index)
    {
        switch (segment)
        {
            case "constant":
                WriteLine($"@{index}");
                WriteLine("D=A");
                PushDToStack();
                break;

            case "local":
            case "argument":
            case "this":
            case "that":
                WritePushSegment(segment, index);
                break;

            case "temp":
                WriteLine($"@{5 + index}");
                WriteLine("D=M");
                PushDToStack();
                break;

            case "pointer":
                WriteLine(index == 0 ? "@THIS" : "@THAT");
                WriteLine("D=M");
                PushDToStack();
                break;

            case "static":
                WriteLine($"@{_fileName}.{index}");
                WriteLine("D=M");
                PushDToStack();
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
                PopStackToD();
                WriteLine($"@{5 + index}");
                WriteLine("M=D");
                break;

            case "pointer":
                PopStackToD();
                WriteLine(index == 0 ? "@THIS" : "@THAT");
                WriteLine("M=D");
                break;

            case "static":
                PopStackToD();
                WriteLine($"@{_fileName}.{index}");
                WriteLine("M=D");
                break;

            default:
                throw new Exception($"Segmento pop não suportado: {segment}");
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

        PopStackToD();

        WriteLine("@R13");
        WriteLine("A=M");
        WriteLine("M=D");
    }

    public void WriteArithmetic(string command)
    {
        switch (command)
        {
            case "add":
                PopStackToD();
                WriteLine("A=A-1");
                WriteLine("M=M+D");
                break;

            case "sub":
                PopStackToD();
                WriteLine("A=A-1");
                WriteLine("M=M-D");
                break;

            case "neg":
                WriteLine("@SP");
                WriteLine("A=M-1");
                WriteLine("M=-M");
                break;

            case "and":
                PopStackToD();
                WriteLine("A=A-1");
                WriteLine("M=D&M");
                break;

            case "or":
                PopStackToD();
                WriteLine("A=A-1");
                WriteLine("M=D|M");
                break;

            case "not":
                WriteLine("@SP");
                WriteLine("A=M-1");
                WriteLine("M=!M");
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

    private void WriteComparison(string jump)
    {
        string trueLabel = $"TRUE_{_labelCounter}";
        string endLabel = $"END_{_labelCounter}";
        _labelCounter++;

        PopStackToD();
        WriteLine("A=A-1");
        WriteLine("D=M-D");

        WriteLine($"@{trueLabel}");
        WriteLine($"D;{jump}");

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

    private string ScopedLabel(string label)
    {
        if (string.IsNullOrEmpty(_currentFunction))
            return label;

        return $"{_currentFunction}${label}";
    }

    public void WriteLabel(string label)
    {
        WriteLine($"({ScopedLabel(label)})");
    }

    public void WriteGoto(string label)
    {
        WriteLine($"@{ScopedLabel(label)}");
        WriteLine("0;JMP");
    }

    public void WriteIf(string label)
    {
        PopStackToD();
        WriteLine($"@{ScopedLabel(label)}");
        WriteLine("D;JNE");
    }

    public void WriteFunction(string functionName, int nLocals)
    {
        _currentFunction = functionName;

        WriteLine($"({functionName})");

        for (int i = 0; i < nLocals; i++)
        {
            WriteLine("@0");
            WriteLine("D=A");
            PushDToStack();
        }
    }

    public void WriteCall(string functionName, int nArgs)
    {
        string returnLabel = $"{functionName}$ret.{_returnCounter}";
        _returnCounter++;

        WriteLine($"@{returnLabel}");
        WriteLine("D=A");
        PushDToStack();

        WriteLine("@LCL");
        WriteLine("D=M");
        PushDToStack();

        WriteLine("@ARG");
        WriteLine("D=M");
        PushDToStack();

        WriteLine("@THIS");
        WriteLine("D=M");
        PushDToStack();

        WriteLine("@THAT");
        WriteLine("D=M");
        PushDToStack();

        WriteLine("@SP");
        WriteLine("D=M");

        WriteLine("@5");
        WriteLine("D=D-A");

        WriteLine($"@{nArgs}");
        WriteLine("D=D-A");

        WriteLine("@ARG");
        WriteLine("M=D");

        WriteLine("@SP");
        WriteLine("D=M");

        WriteLine("@LCL");
        WriteLine("M=D");

        WriteLine($"@{functionName}");
        WriteLine("0;JMP");

        WriteLine($"({returnLabel})");
    }

    public void WriteReturn()
    {
        // FRAME = LCL
        WriteLine("@LCL");
        WriteLine("D=M");
        WriteLine("@R13");
        WriteLine("M=D");

        // RET = *(FRAME - 5)
        WriteLine("@5");
        WriteLine("A=D-A");
        WriteLine("D=M");
        WriteLine("@R14");
        WriteLine("M=D");

        // *ARG = pop()
        PopStackToD();
        WriteLine("@ARG");
        WriteLine("A=M");
        WriteLine("M=D");

        // SP = ARG + 1
        WriteLine("@ARG");
        WriteLine("D=M+1");
        WriteLine("@SP");
        WriteLine("M=D");

        // THAT = *(FRAME - 1)
        WriteLine("@R13");
        WriteLine("AM=M-1");
        WriteLine("D=M");
        WriteLine("@THAT");
        WriteLine("M=D");

        // THIS = *(FRAME - 2)
        WriteLine("@R13");
        WriteLine("AM=M-1");
        WriteLine("D=M");
        WriteLine("@THIS");
        WriteLine("M=D");

        // ARG = *(FRAME - 3)
        WriteLine("@R13");
        WriteLine("AM=M-1");
        WriteLine("D=M");
        WriteLine("@ARG");
        WriteLine("M=D");

        // LCL = *(FRAME - 4)
        WriteLine("@R13");
        WriteLine("AM=M-1");
        WriteLine("D=M");
        WriteLine("@LCL");
        WriteLine("M=D");

        // goto RET
        WriteLine("@R14");
        WriteLine("A=M");
        WriteLine("0;JMP");
    }

    public void Close()
    {
        _writer.Close();
    }
}