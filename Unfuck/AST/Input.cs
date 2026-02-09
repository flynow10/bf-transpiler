namespace brainfuck_transpiler.Unfuck.AST;

public class Input : Expression
{
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Input");
    }
}