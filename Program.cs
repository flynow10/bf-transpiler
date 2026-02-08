using brainfuck_transpiler.Brainfuck;
using brainfuck_transpiler.Unfuck;

// string codeFile = FileUtils.LoadFile(args[0]);
//
// List<Lexer.Token> tokens = Lexer.Tokenize(codeFile);
//
// Parser parser = new Parser(tokens);
// Block block = parser.Parse();
// block.PrintTree(0);

Transpiler tp = new Transpiler();

tp.GenerateString("Boop");
Console.WriteLine(tp.BFCode);

BrainfuckParser parser = new BrainfuckParser();

parser.LoadCode(tp.BFCode);

Console.WriteLine(parser.Execute());
