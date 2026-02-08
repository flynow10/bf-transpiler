namespace brainfuck_transpiler.Unfuck.AST;

public class Print(Expression expression) : Statement
{
    public readonly Expression Expression = expression;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Print{{");
        Expression.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}