namespace brainfuck_transpiler.Unfuck.AST;

public class Variable(string identifier) : Expression
{
    private string identifier = identifier;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Id({identifier})");
    }
}