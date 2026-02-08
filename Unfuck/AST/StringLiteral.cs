namespace brainfuck_transpiler.Unfuck.AST;

public class StringLiteral(string value) : Expression
{
    public readonly string Value = value;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Lit(\"{Value}\")");
    }
}