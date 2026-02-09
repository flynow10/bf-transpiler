using brainfuck_transpiler.Brainfuck;
using brainfuck_transpiler.Unfuck;
using brainfuck_transpiler.Unfuck.AST;
using brainfuck_transpiler.Utils;

string? outputFile = null;
string? inputFile = null;
bool debug = false;
bool execute = false;

int ParseOption(string argument, int index, string[] args)
{
    
    if (argument == "-o")
    {
        outputFile = args[index + 1];
        return index + 2;
    }

    if (argument == "-d")
    {
        debug = true;
        return index + 1;
    }

    if (argument == "-s")
    {
        Transpiler.HeapStart = int.Parse(args[index + 1]);
        return index + 2;
    }

    if (argument == "-b")
    {
        execute = true;
        return index + 1;
    }

    if (inputFile != null)
    {
        Console.WriteLine("Unrecognized option \"" + argument + "\"");
        Environment.Exit(0);
    }
    inputFile = args[index];
    return index + 1;
}

int i = 0;
while (i < args.Length)
{
    i = ParseOption(args[i], i, args);
}

if (i == 0)
{
    Console.WriteLine("Usage: unfuck <inputfile> [<options>]");
    Console.WriteLine();
    Console.WriteLine("  -o <outputfile>  saves output to a file instead of printing to stdout");
    Console.WriteLine("  -b               treats the input file as brainfuck code instead of unfuck");
    Console.WriteLine("  -d               enables debugging output");
    Console.WriteLine("  -s <size>        sets the maximum stack size");
    return 0;
}

if (inputFile == null)
{
    Console.WriteLine("No input file specified.");
    return -1;
}

string codeFile = FileUtils.LoadFile(inputFile);
string outputText;
if (execute)
{
    BrainfuckParser bfParser = new BrainfuckParser(Console.OpenStandardInput(), debug);
    bfParser.LoadCode(codeFile);
    outputText = bfParser.Execute();
}
else
{
    List<Lexer.Token> tokens = Lexer.Tokenize(codeFile);

    Parser parser = new Parser(tokens);
    Block block = parser.Parse();

    Transpiler tp = new Transpiler(debug);

    tp.CompileBlock(block);

    outputText = tp.GetCode();
}

if (outputFile != null)
{
    if (!execute)
    {
        outputText =
            "#!/Users/natewagner/Code/MiniProjects/brainfuck-transpiler/bin/Debug/net9.0/brainfuck-transpiler -b\n" +
            outputText;
    }
    FileUtils.SaveFile(outputFile, outputText);
}
else
{
    Console.WriteLine(outputText);
}

return 0;
