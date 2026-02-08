namespace brainfuck_transpiler.Unfuck;

public class InvalidTokenException : Exception
{
    public InvalidTokenException(Lexer.TokenType[] expected, Lexer.TokenType actual) : base($"Expected token \"{String.Join(", ", expected.Select(t => t.ToString()).ToArray())}\", actual token \"{actual}\".")
    {
    }
}