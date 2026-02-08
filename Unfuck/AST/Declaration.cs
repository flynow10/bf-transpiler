namespace brainfuck_transpiler.Unfuck.AST;

public class Declaration(DataType type, string identifier, Expression expression) : Statement
{
    public readonly DataType Type = type;
    public readonly string Identifier = identifier;
    public readonly Expression Expression = expression;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Decl({Type}, {Identifier}) {{");
        Expression.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}