namespace brainfuck_transpiler.Unfuck.AST;

public class Assignment(string identifier, Expression expression) : Statement
{
    private string identifier = identifier;
    private Expression expression = expression;


    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Assign({identifier}) {{");
        expression.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}