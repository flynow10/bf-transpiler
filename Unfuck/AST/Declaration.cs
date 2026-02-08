namespace brainfuck_transpiler.Unfuck.AST;

public class Declaration(DataType type, string identifier, Expression expression) : Statement
{
    private DataType type = type;
    private string identifier = identifier;
    private Expression expression = expression;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Decl({type}, {identifier}) {{");
        expression.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}