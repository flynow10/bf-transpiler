namespace brainfuck_transpiler.Utils;

public static class NumberUtils
{
    public static int SafeMod(int x, int m)
    {
        int r = x%m;
        return r<0 ? r+m : r;
    }
}