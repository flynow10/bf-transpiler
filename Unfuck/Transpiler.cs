using brainfuck_transpiler.Unfuck.AST;

namespace brainfuck_transpiler.Unfuck;

public class Transpiler
{
    public string BFCode = "";
    
    public Transpiler()
    {
    }

    public void GenerateString(string text)
    {
        foreach (char c in text)
        {
            BFCode += CreateNumber((byte)c);
            BFCode += ".[-]";
        }
    }

    private string CreateNumber(byte number)
    {
        int nearestSquare = (int)Math.Round(Math.Sqrt(number));
        int offset = number - nearestSquare * nearestSquare;

        string numberGen = offset >= 0 ? new String('+', offset) : new String('-', -offset);
        numberGen += ">";
        numberGen += new String('+', nearestSquare);
        numberGen += "[<";
        numberGen += new String('+', nearestSquare);
        numberGen += ">-]<";
        return numberGen;
    }
}