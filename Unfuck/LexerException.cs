namespace brainfuck_transpiler.Unfuck;

public class LexerException : Exception
{
    public LexerException(string? message) : base(message)
    {
    }
}