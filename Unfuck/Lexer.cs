using System.Text.RegularExpressions;

namespace brainfuck_transpiler.Unfuck;

public static class Lexer
{
    private static readonly Dictionary<Regex, TokenType> matchers = new()
    {
        {new Regex("^string|int"), TokenType.Type},
        {new Regex("^input"), TokenType.Input},
        {new Regex("^print"), TokenType.Print},
        {new Regex("^view"), TokenType.View},
        {new Regex("^loop"), TokenType.Loop},
        {new Regex("^if"), TokenType.If},
        {new Regex("^else"), TokenType.Else},
        {new Regex("^[a-zA-Z_][a-zA-Z_0-9]*"), TokenType.ID},
        {new Regex("^[0-9]+"), TokenType.Number},
        {new Regex(@"^""(?:[^""\\]|\\.)*"""), TokenType.String},
        {new Regex(@"^\("), TokenType.LParen},
        {new Regex(@"^\)"), TokenType.RParen},
        {new Regex(@"^\{"), TokenType.LBracket},
        {new Regex(@"^\}"), TokenType.RBracket},
        {new Regex(@"^\["), TokenType.LSquare},
        {new Regex(@"^\]"), TokenType.RSquare},
        {new Regex(@"^\;"), TokenType.Semicolon},
        {new Regex(@"^\=\="), TokenType.Equal},
        {new Regex(@"^\!\="), TokenType.NotEqual},
        {new Regex(@"^\="), TokenType.Assignment},
        {new Regex(@"^[\+\-\*\/]"), TokenType.Operator},
    };
    
    public static List<Token> Tokenize(string input)
    {
        List<Token> tokens = new List<Token>();

        while (input.Length > 0)
        {
            if (Char.IsWhiteSpace(input[0]) || input[0] == '\n' || input[0] == '\r')
            {
                input = input.Substring(1);
                continue;
            }

            Match commentMatch = Regex.Match(input, @"^\/\/[^\n]*\n?");
            if (commentMatch is { Success: true, Index: 0 })
            {
                input = input.Substring(commentMatch.Length);
                continue;
            }
            bool isMatch = false;
            foreach (var matcher in matchers)
            {
                Regex re = matcher.Key;
                Match match = re.Match(input);
                if (!match.Success || match.Index != 0)
                    continue;
                string value = match.Value;
                input = input.Substring(match.Length);
                tokens.Add(new Token(matcher.Value, value));
                isMatch = true;
                break;
            }

            if (!isMatch)
            {
                throw new LexerException($"Unrecognized character '{input[0]}'.");
            }
        }
        tokens.Add(new Token(TokenType.EOF, string.Empty));
        return tokens;
    }
    
    public record struct Token(TokenType Type, string Value);
    public enum TokenType
    {
        Type,
        Input,
        Print,
        View,
        Loop,
        If,
        Else,
        ID,
        Number,
        String,
        LParen,
        RParen,
        LBracket,
        RBracket,
        LSquare,
        RSquare,
        Semicolon,
        Equal,
        NotEqual,
        Assignment,
        Operator,
        EOF
    }
}