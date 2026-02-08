namespace brainfuck_transpiler.Unfuck.AST;

public class Variable(string identifier) : Expression
{
    public string Identifier = identifier;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Id({Identifier})");
    }
}