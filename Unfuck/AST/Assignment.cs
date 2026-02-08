namespace brainfuck_transpiler.Unfuck.AST;

public class Assignment(string identifier, Expression expression) : Statement
{
    public string Identifier = identifier;
    public Expression Expression = expression;


    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Assign({Identifier}) {{");
        Expression.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}