using brainfuck_transpiler.Brainfuck;
using brainfuck_transpiler.Unfuck;
using brainfuck_transpiler.Unfuck.AST;

// string codeFile = FileUtils.LoadFile(args[0]);

List<Lexer.Token> tokens = Lexer.Tokenize("int a = 65;\n" +
                                          "int b = 2 + a;\n" +
                                          "print(a);\n" +
                                          "print(b);");

Parser parser = new Parser(tokens);
Block block = parser.Parse();
// block.PrintTree(0);

Transpiler tp = new Transpiler();

// tp.PushStack(65);
// tp.StorePop("_i1_0");
// tp.PushStack(2);
// tp.LoadMemSafe("_i1_0");
// tp.Add();
// tp.StorePop("_i1_1");
// tp.LoadMemSafe("_i1_0");
// tp.StorePop("_i1_2");
// tp.LoadMemSafe("_i1_2");
// tp.PrintPopByte();


foreach (Statement blockStatement in block.Statements)
{
    tp.CompileStatement(blockStatement);
}

string bfCode = tp.GetCode();

Console.WriteLine(bfCode);

BrainfuckParser bfParser = new BrainfuckParser();

bfParser.LoadCode(bfCode);

Console.WriteLine(bfParser.Execute());
Console.WriteLine(bfParser.GetMemoryAsString(0, 11));
Console.WriteLine(bfParser.GetMemoryAsString(Transpiler.HEAP_START, 11));
