namespace brainfuck_transpiler.Unfuck.AST;

public class Input(Expression numReads) : Expression
{
    public Expression NumReads = numReads;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Input {{");
        NumReads.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}