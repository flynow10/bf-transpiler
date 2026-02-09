using brainfuck_transpiler.Brainfuck;
using brainfuck_transpiler.Unfuck;
using brainfuck_transpiler.Unfuck.AST;
using brainfuck_transpiler.Utils;

string codeFile = FileUtils.LoadFile(args[0]);
// string testProgram = "int a = 65;\n" +
//                      "loop(3) {" +
//                      "  a = a + 1;\n" +
//                      "  print(a);" +
//                      "}";
List<Lexer.Token> tokens = Lexer.Tokenize(codeFile);
// Console.WriteLine(String.Join("\n", tokens.Select(t => t.Type.ToString())));

Parser parser = new Parser(tokens);
Block block = parser.Parse();
// block.PrintTree(0);

Transpiler tp = new Transpiler(true);

// tp.PushStack(6);
// tp.PushStack(10);
// tp.Divide();

tp.CompileBlock(block);

string bfCode = tp.GetCode();

Console.WriteLine(bfCode);

BrainfuckParser bfParser = new BrainfuckParser(false);

bfParser.LoadCode(bfCode);

Console.WriteLine(bfParser.Execute());
Console.WriteLine(bfParser.GetMemoryAsString(0, 11));
Console.WriteLine(bfParser.GetMemoryAsString(Transpiler.HEAP_START, 11));
