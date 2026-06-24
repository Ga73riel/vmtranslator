using VMTranslator.Parser;
using VMTranslator.CodeWriter;

if (args.Length != 1)
{
    Console.WriteLine("Uso:");
    Console.WriteLine("dotnet run arquivo.vm");
    Console.WriteLine("dotnet run diretorio");
    return;
}

string inputPath = args[0];

if (!File.Exists(inputPath) && !Directory.Exists(inputPath))
{
    Console.WriteLine($"Entrada não encontrada: {inputPath}");
    return;
}

List<string> vmFiles = new();
string outputFile;
bool isDirectory = Directory.Exists(inputPath);

if (isDirectory)
{
    vmFiles = Directory.GetFiles(inputPath, "*.vm").ToList();

    string directoryName = new DirectoryInfo(inputPath).Name;
    outputFile = Path.Combine(inputPath, $"{directoryName}.asm");
}
else
{
    vmFiles.Add(inputPath);
    outputFile = Path.ChangeExtension(inputPath, ".asm");
}

CodeWriter writer = new(outputFile, writeBootstrap: isDirectory);

foreach (string vmFile in vmFiles)
{
    writer.SetFileName(Path.GetFileNameWithoutExtension(vmFile));

    Parser parser = new(vmFile);

    while (parser.HasMoreCommands())
    {
        parser.Advance();

        switch (parser.GetCommandType())
        {
            case CommandType.C_PUSH:
                writer.WritePush(parser.Arg1(), parser.Arg2());
                break;

            case CommandType.C_POP:
                writer.WritePop(parser.Arg1(), parser.Arg2());
                break;

            case CommandType.C_ARITHMETIC:
                writer.WriteArithmetic(parser.Arg1());
                break;

            case CommandType.C_LABEL:
                writer.WriteLabel(parser.Arg1());
                break;

            case CommandType.C_GOTO:
                writer.WriteGoto(parser.Arg1());
                break;

            case CommandType.C_IF:
                writer.WriteIf(parser.Arg1());
                break;

            case CommandType.C_FUNCTION:
                writer.WriteFunction(parser.Arg1(), parser.Arg2());
                break;

            case CommandType.C_CALL:
                writer.WriteCall(parser.Arg1(), parser.Arg2());
                break;

            case CommandType.C_RETURN:
                writer.WriteReturn();
                break;
        }
    }
}

writer.Close();

Console.WriteLine($"Arquivo gerado: {outputFile}");