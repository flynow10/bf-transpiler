namespace brainfuck_transpiler.Brainfuck;

public class BrainfuckException : Exception
{
    public BrainfuckException() { }

    public BrainfuckException(string? message)
        : base(message) { }
}