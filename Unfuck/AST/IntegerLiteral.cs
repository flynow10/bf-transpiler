namespace brainfuck_transpiler.Unfuck.AST;

public class IntegerLiteral(int value) : Expression
{
    public readonly int Value = value;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Lit({Value})");
    }
}