namespace brainfuck_transpiler.Unfuck.AST;

public class IndexExpression(string identifier, Expression index) : Expression
{
    private string identifier = identifier;
    private Expression index = index;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Idx({identifier}) {{");
        index.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}