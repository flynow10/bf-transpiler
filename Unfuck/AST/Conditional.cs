namespace brainfuck_transpiler.Unfuck.AST;

public class Conditional : Statement
{
    private Condition condition;
    private Block trueBlock;
    private Block? falseBlock;

    public Conditional(Condition condition, Block trueBlock)
    {
        this.condition = condition;
        this.trueBlock = trueBlock;
    }

    public Conditional(Condition condition, Block trueBlock, Block falseBlock)
    {
        this.condition = condition;
        this.trueBlock = trueBlock;
        this.falseBlock = falseBlock;
    }

    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}If cond{{");
        condition.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}then{{");
        trueBlock.PrintTree(indent + 1);
        if (falseBlock != null)
        {
            Console.WriteLine($"{GetIndent(indent)}}}else{{");
            falseBlock.PrintTree(indent + 1);
        }
        Console.WriteLine($"{GetIndent(indent)}}}");
    }
}