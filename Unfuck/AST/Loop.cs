namespace brainfuck_transpiler.Unfuck.AST;

public class Loop(Expression expression, Block loopBlock) : Statement
{
    private Expression expression = expression;
    private Block loopBlock = loopBlock;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Loop count{{");
        expression.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}block{{");
        loopBlock.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}