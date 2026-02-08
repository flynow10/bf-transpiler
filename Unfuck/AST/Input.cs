namespace brainfuck_transpiler.Unfuck.AST;

public class Input(Expression numReads) : Expression
{
    private Expression numReads = numReads;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Input {{");
        numReads.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}