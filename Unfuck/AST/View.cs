namespace brainfuck_transpiler.Unfuck.AST;

public class View(Expression expression) : Statement
{
    public readonly Expression Expression = expression;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}View{{");
        Expression.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}