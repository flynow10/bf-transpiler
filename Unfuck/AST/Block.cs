namespace brainfuck_transpiler.Unfuck.AST;

public class Block(List<Statement> statements) : ASTNode
{
    public readonly List<Statement> Statements = statements;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Block {{");
        foreach (var s in Statements)
        {
            s.PrintTree(indent + 1);
        }
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}