namespace brainfuck_transpiler.Unfuck.AST;

public class Condition(Expression lhs, ComparisonType comparison, Expression rhs) : ASTNode
{
    private Expression lhs = lhs;
    private ComparisonType comparison = comparison;
    private Expression rhs = rhs;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Condition({comparison}) {{");
        lhs.PrintTree(indent + 1);
        rhs.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}