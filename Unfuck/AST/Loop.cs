namespace brainfuck_transpiler.Unfuck.AST;

public class Loop(Expression expression, Block loopBlock) : Statement
{
    public Expression Expression = expression;
    public Block LoopBlock = loopBlock;
    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}Loop count{{");
        Expression.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}block{{");
        LoopBlock.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}