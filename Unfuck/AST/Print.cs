namespace brainfuck_transpiler.Unfuck.AST;

public class Print(Expression expression) : Statement
{
    private Expression expression = expression;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Print{{");
        expression.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}