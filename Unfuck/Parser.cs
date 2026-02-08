using brainfuck_transpiler.Unfuck.AST;

namespace brainfuck_transpiler.Unfuck;

public class Parser
{
    private Lexer.Token[] tokens;
    private int tokenIndex;
    
    private Lexer.Token CurrentToken => tokens[tokenIndex];
    
    public Parser(List<Lexer.Token> tokens)
    {
        this.tokens = tokens.ToArray();
    }

    public Block Parse()
    {
        return ParseBlock();
    }

    private Block ParseBlock()
    {
        List<Statement> statements = new List<Statement>();
        while (!new[] { Lexer.TokenType.EOF, Lexer.TokenType.RBracket }.Contains(CurrentToken.Type))
        {
            statements.Add(ParseStatement());
        }
        return new Block(statements);
    }

    private Statement ParseStatement()
    {
        switch (CurrentToken.Type)
        {
            case Lexer.TokenType.Type:
                Declaration declaration = ParseDeclaration();
                Eat(Lexer.TokenType.Semicolon);
                return declaration;
            case Lexer.TokenType.ID:
                Assignment assignment = ParseAssignment();
                Eat(Lexer.TokenType.Semicolon);
                return assignment;
            case Lexer.TokenType.Loop:
                return ParseLoop();
            case Lexer.TokenType.If:
                return ParseConditional();
            case Lexer.TokenType.Print:
                Print print = ParsePrint();
                Eat(Lexer.TokenType.Semicolon);
                return print;
            case Lexer.TokenType.View:
                View view = ParseView();
                Eat(Lexer.TokenType.Semicolon);
                return view;
            default:
                Eat(Lexer.TokenType.Type);
                return null!;
        }
    }

    private Declaration ParseDeclaration()
    {
        Lexer.Token type = Eat(Lexer.TokenType.Type);
        Lexer.Token identifier = Eat(Lexer.TokenType.ID);
        Eat(Lexer.TokenType.Assignment);
        Expression expression = Expression.ConstantFold(ParseExpression());
        DataType dataType = type.Value switch
        {
            "string" => DataType.String,
            "int" => DataType.Integer,
            _ => throw new ArgumentOutOfRangeException()
        };
        return new Declaration(dataType, identifier.Value, expression);
    }

    private Assignment ParseAssignment()
    {
        Lexer.Token identifier = Eat(Lexer.TokenType.ID);
        Eat(Lexer.TokenType.Assignment);
        Expression expression = Expression.ConstantFold(ParseExpression());
        return new Assignment(identifier.Value, expression);
    }

    private Loop ParseLoop()
    {
        Eat(Lexer.TokenType.Loop);
        Eat(Lexer.TokenType.LParen);
        Expression loopCount = Expression.ConstantFold(ParseExpression());
        Eat(Lexer.TokenType.RParen);
        Eat(Lexer.TokenType.LBracket);
        Block block = ParseBlock();
        Eat(Lexer.TokenType.RBracket);
        return new Loop(loopCount, block);
    }

    private Conditional ParseConditional()
    {
        Eat(Lexer.TokenType.If);
        Eat(Lexer.TokenType.LParen);
        Condition condition = ParseCondition();
        Eat(Lexer.TokenType.RParen);
        Eat(Lexer.TokenType.LBracket);
        Block trueBlock = ParseBlock();
        Eat(Lexer.TokenType.RBracket);
        if (CurrentToken.Type != Lexer.TokenType.Else)
            return new Conditional(condition, trueBlock);
        Eat(Lexer.TokenType.Else);
        Eat(Lexer.TokenType.LBracket);
        Block falseBlock = ParseBlock();
        Eat(Lexer.TokenType.RBracket);
        return new Conditional(condition, trueBlock, falseBlock);
    }

    private Print ParsePrint()
    {
        Eat(Lexer.TokenType.Print);
        Eat(Lexer.TokenType.LParen);
        Expression expression = Expression.ConstantFold(ParseExpression());
        Eat(Lexer.TokenType.RParen);
        return new Print(expression);
    }

    private View ParseView()
    {
        Eat(Lexer.TokenType.View);
        Eat(Lexer.TokenType.LParen);
        Expression expression = Expression.ConstantFold(ParseExpression());
        Eat(Lexer.TokenType.RParen);
        return new View(expression);
    }

    private Condition ParseCondition()
    {
        Expression lhs = Expression.ConstantFold(ParseExpression());
        Lexer.Token comparison = Eat(Lexer.TokenType.Equal, Lexer.TokenType.NotEqual);
        Expression rhs = Expression.ConstantFold(ParseExpression());
        ComparisonType comparisonType = comparison.Value switch
        {
            "==" => ComparisonType.Equal,
            "!=" => ComparisonType.NotEqual,
            _ => throw new ArgumentOutOfRangeException()
        };
        return new Condition(lhs, comparisonType, rhs);
    }

    //    expr            : term (( PLUS | MINUS ) term )* | STRING | tralse
    //    term            : factor (( MULTIPLY | DIVIDE ) term )*
    //    factor          : INTEGER | LPARENTHESES expr RPARENTHESES | variable | task_call

    private Expression ParseExpression()
    {
        Expression lhs = ParseTerm();
        if (CurrentToken.Type != Lexer.TokenType.Operator || !new [] {"+", "-"}.Contains(CurrentToken.Value))
            return lhs;
        Lexer.Token op = Eat(Lexer.TokenType.Operator);
        BinaryExpression.Operator @operator = op.Value switch
        {
            "+" => BinaryExpression.Operator.Add,
            "-" => BinaryExpression.Operator.Sub,
            _ => throw new ArgumentOutOfRangeException()
        };
        Expression rhs = ParseExpression();
        return new BinaryExpression(lhs, @operator, rhs);
    }

    private Expression ParseTerm()
    {
        Expression lhs = ParseFactor();
        if (CurrentToken.Type != Lexer.TokenType.Operator || !new [] {"*", "/"}.Contains(CurrentToken.Value))
            return lhs;
        Lexer.Token op = Eat(Lexer.TokenType.Operator);
        BinaryExpression.Operator @operator = op.Value switch
        {
            "*" => BinaryExpression.Operator.Mul,
            "/" => BinaryExpression.Operator.Div,
            _ => throw new ArgumentOutOfRangeException()
        };
        Expression rhs = ParseTerm();
        return  new BinaryExpression(lhs, @operator, rhs);
    }

    private Expression ParseFactor()
    {
        switch (CurrentToken.Type)
        {
            case Lexer.TokenType.ID:
                return ParseVariableExpression();
            case Lexer.TokenType.LParen:
                Eat(Lexer.TokenType.LParen);
                Expression expr = ParseExpression();
                Eat(Lexer.TokenType.RParen);
                return expr;
            case Lexer.TokenType.Number:
                return ParseIntegerLiteral();
            case Lexer.TokenType.String:
                return ParseStringLiteral();
            case Lexer.TokenType.Input:
                return ParseInput();
            default:
                Eat(Lexer.TokenType.ID, Lexer.TokenType.LParen, Lexer.TokenType.Number,
                    Lexer.TokenType.String, Lexer.TokenType.Input);
                throw null!;
        }
    }

    private Expression ParseVariableExpression()
    {
        Lexer.Token identifier = Eat(Lexer.TokenType.ID);
        if (CurrentToken.Type != Lexer.TokenType.LSquare)
            return new Variable(identifier.Value);
        Eat(Lexer.TokenType.LSquare);
        Expression index = ParseExpression();
        Eat(Lexer.TokenType.RSquare);
        return new IndexExpression(identifier.Value, index);
    }

    private Expression ParseIntegerLiteral()
    {
        Lexer.Token number = Eat(Lexer.TokenType.Number);
        int value = int.Parse(number.Value);
        return new IntegerLiteral(value);
    }

    private Expression ParseStringLiteral()
    {
        Lexer.Token value = Eat(Lexer.TokenType.String);
        return new StringLiteral(value.Value.Substring(1, value.Value.Length - 2));
    }

    private Expression ParseInput()
    {
        Eat(Lexer.TokenType.Input);
        Eat(Lexer.TokenType.LParen);
        Expression numReads = ParseExpression();
        Eat(Lexer.TokenType.RParen);
        return new Input(numReads);
    }

    private Lexer.Token Eat(params Lexer.TokenType[] types)
    {
        Lexer.Token token = CurrentToken;
        if (!types.Contains(CurrentToken.Type))
        {
            throw new InvalidTokenException(types, CurrentToken.Type);
        }
        tokenIndex++;
        return token;
    }
}