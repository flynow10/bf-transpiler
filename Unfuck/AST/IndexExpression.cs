namespace brainfuck_transpiler.Unfuck.AST;

public class IndexExpression(string identifier, Expression index) : Expression
{
    private string identifier = identifier;
    public Expression Index = index;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Idx({identifier}) {{");
        Index.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}