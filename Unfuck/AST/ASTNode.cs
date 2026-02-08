namespace brainfuck_transpiler.Unfuck.AST;

public abstract class ASTNode
{
    public abstract void PrintTree(int indent);

    protected String GetIndent(int indent)
    {
        String indentStr = "";
        for (int i = 0; i < indent; i++)
            indentStr += " ";
        return indentStr;
    }
}