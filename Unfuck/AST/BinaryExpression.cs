namespace brainfuck_transpiler.Unfuck.AST;

public class BinaryExpression(Expression left, BinaryExpression.Operator op, Expression right)
    : Expression
{
    public Expression Left = left;
    public Operator Op = op;
    public Expression Right = right;

    public enum Operator
    {
        Add,
        Sub,
        Mul,
        Div
    }

    public override void PrintTree(int indent)
    {
        Console.WriteLine($"{GetIndent(indent)}BinOp({Op}) {{");
        Left.PrintTree(indent + 1);
        Right.PrintTree(indent + 1);
        Console.WriteLine($"{GetIndent(indent)}}}");
    }

    public bool IsAddition() => Op == Operator.Add;

    public int Evalute(int left, int right)
    {
        switch (Op)
        {
            case Operator.Add:
                return left + right;
            case Operator.Sub:
                return left - right;
            case Operator.Mul:
                return left * right;
            case Operator.Div:
                return left / right;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}