using VMTranslator.Parser;
using VMTranslator.CodeWriter;

if (args.Length != 1)
{
    Console.WriteLine("Uso: dotnet run arquivo.vm");
    return;
}

string inputFile = args[0];

if (!File.Exists(inputFile))
{
    Console.WriteLine($"Arquivo não encontrado: {inputFile}");
    return;
}

string outputFile = Path.ChangeExtension(inputFile, ".asm");

Parser parser = new(inputFile);
CodeWriter writer = new(outputFile);

while (parser.HasMoreCommands())
{
    parser.Advance();

    // Despacha cada comando VM para o gerador Assembly correspondente.
    switch (parser.GetCommandType())
    {
        case CommandType.C_PUSH:
            writer.WritePush(
                parser.Arg1(),
                parser.Arg2());
            break;

        case CommandType.C_POP:
            writer.WritePop(
                parser.Arg1(),
                parser.Arg2());
            break;

        case CommandType.C_ARITHMETIC:
            writer.WriteArithmetic(
                parser.Arg1());
            break;
    }
}

writer.Close();

Console.WriteLine($"Arquivo gerado: {outputFile}");