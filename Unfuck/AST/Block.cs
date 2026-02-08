namespace brainfuck_transpiler.Unfuck.AST;

public class Block(List<Statement> statements) : ASTNode
{
    private List<Statement> statements = statements;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Block {{");
        foreach (var s in statements)
        {
            s.PrintTree(indent + 1);
        }
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}