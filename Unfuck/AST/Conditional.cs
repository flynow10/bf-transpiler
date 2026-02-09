namespace brainfuck_transpiler.Unfuck.AST;

public class Conditional : Statement
{
    public Condition Condition;
    public Block TrueBlock;
    public Block? FalseBlock;

    public Conditional(Condition condition, Block trueBlock)
    {
        this.Condition = condition;
        this.TrueBlock = trueBlock;
    }

    public Conditional(Condition condition, Block trueBlock, Block falseBlock)
    {
        this.Condition = condition;
        this.TrueBlock = trueBlock;
        this.FalseBlock = falseBlock;
    }

    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}If cond{{");
        Condition.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}then{{");
        TrueBlock.PrintTree(indent + 1);
        if (FalseBlock != null)
        {
            Console.WriteLine($"{GetIndent(indent)}}}else{{");
            FalseBlock.PrintTree(indent + 1);
        }
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}