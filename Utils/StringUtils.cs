namespace brainfuck_transpiler.Utils;

public static class StringUtils
{
    public static string Repeat(this string s, int n)
    {
        string output = string.Empty;
        for (int i = 0; i < n; i++)
        {
            output += s;
        }
        return output;
    }
}