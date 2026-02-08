namespace brainfuck_transpiler.Unfuck.AST;

public abstract class Expression : ASTNode
{
    public static Expression ConstantFold(Expression node)
    {
        if (node is BinaryExpression binExp)
        {
            binExp.Left = ConstantFold(binExp.Left);
            binExp.Right = ConstantFold(binExp.Right);

            if (binExp.IsAddition() && binExp is { Left: StringLiteral leftStr, Right: StringLiteral rightStr })
            {
                return new StringLiteral(leftStr.Value + rightStr.Value);
            }

            if (binExp is { Left: IntegerLiteral leftInt, Right: IntegerLiteral rightInt })
            {
                return new IntegerLiteral(binExp.Evalute(leftInt.Value, rightInt.Value));
            }
        }

        if (node is Input input)
        {
            input.NumReads = ConstantFold(input.NumReads);
        }

        if (node is IndexExpression index)
        {
            index.Index = ConstantFold(index.Index);
        }

        return node;
    }
}