namespace brainfuck_transpiler.Unfuck.AST;

public class Condition(Expression lhs, ComparisonType comparison, Expression rhs) : ASTNode
{
    public Expression LHS = lhs;
    public ComparisonType Comparison = comparison;
    public Expression RHS = rhs;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Condition({Comparison}) {{");
        LHS.PrintTree(indent + 1);
        RHS.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}