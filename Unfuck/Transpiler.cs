using brainfuck_transpiler.Unfuck.AST;
using brainfuck_transpiler.Utils;
using BinaryExpression = brainfuck_transpiler.Unfuck.AST.BinaryExpression;
using Expression = brainfuck_transpiler.Unfuck.AST.Expression;

namespace brainfuck_transpiler.Unfuck;

public class Transpiler
{
    public static int HeapStart = 1 << 4;
    private int maxStackSize => HeapStart - 5;

    private string BFCode = "";
    private int stackPointer;
    private Stack<int> loopStack = new();
    private Stack<int> conditionalStack = new();
    private int heapPointer = HeapStart;
    
    private Dictionary<string, int> pointers = new();
    private Dictionary<string, int> pointerSizes = new();
    private Dictionary<string, DataType> pointerTypes = new();

    private Stack<SymbolTable> symbolTableStack = new([new SymbolTable()]);
    private SymbolTable topScope => symbolTableStack.Peek();
    private int identifierIndex = 0;
    
    public bool Debug;

    public Transpiler(bool debug = false)
    {
        Debug = debug;
    }

    public void CompileBlock(Block block)
    {
        foreach (Statement statement in block.Statements)
        {
            CompileStatement(statement);
        }
    }

    private void CompileStatement(Statement statement)
    {
        if (statement is Declaration declaration)
        {
            CompileDeclaration(declaration);
            return;
        }

        if (statement is Assignment assignment)
        {
            CompileAssignment(assignment);
            return;
        }

        if (statement is Print printStatement)
        {
            CompilePrint(printStatement);
            return;
        }

        if (statement is View viewStatement)
        {
            CompileView(viewStatement);
            return;
        }

        if (statement is Loop loop)
        {
            CompileLoop(loop);
            return;
        }

        if (statement is Conditional conditional)
        {
            CompileConditional(conditional);
            return;
        }
    }

    private void CompileDeclaration(Declaration declaration)
    {
        string id = declaration.Identifier;

        if (topScope.HasVariable(id))
        {
            throw new TranspilerException("Variable \"" + id + "\" is already declared!");
        }
        
        (string location, DataType type) = CompileExpression(declaration.Expression);

        if (declaration.Type != type)
        {
            throw new TranspilerException("Cannot assign expression of type " + type + " to variable of type " + declaration.Type + "!");
        }
        
        topScope.Variables.Add(id, new SymbolTable.Variable(id, type, location));
    }

    private void CompileAssignment(Assignment assignment)
    {
        string id = assignment.Identifier;
        if (!topScope.TryGetVariable(id, out var variable))
        {
            throw new TranspilerException("Variable '" + id + "' has not been declared!");
        }

        (string location, DataType type) = CompileExpression(assignment.Expression);

        if (variable.Type != type)
        {
            throw new TranspilerException("Cannot assign expression of type " + type + " to variable of type " + variable.Type + "!");
        }

        if (variable.Location == null)
        {
            topScope.SetVariable(id, new SymbolTable.Variable(id, type, location));
        }
        else
        {
            MoveMemByte(location, variable.Location);
        }
    }

    private void CompilePrint(Print print)
    {
        (string location, DataType type) = CompileExpression(print.Expression);

        if (type == DataType.Integer)
        {
            LoadMem(location);
            PrintPopByte();
        }
        else
        {
            PrintString(location);
        }
    }

    private void CompileView(View view)
    {
        (string location, DataType type) = CompileExpression(view.Expression);

        if (type != DataType.Integer)
        {
            throw new TranspilerException("Unable to view expression of type " +  type + "!");
        }
        
        LoadMem(location);
        PrintPopInteger();
    }

    private void CompileLoop(Loop loop)
    {
        (string location, DataType type) = CompileExpression(loop.Expression);

        if (type != DataType.Integer)
        {
            throw new TranspilerException("Loop must be of type integer!");
        }
        
        LoadMem(location);
        Loop();
        symbolTableStack.Push(new SymbolTable(topScope));
        CompileBlock(loop.LoopBlock);
        PopScope();
        EndLoop();
    }

    private void CompileConditional(Conditional conditional)
    {
        CompileCondition(conditional.Condition);
        IfTrue();
        symbolTableStack.Push(new  SymbolTable(topScope));
        CompileBlock(conditional.TrueBlock);
        PopScope();
        if (conditional.FalseBlock == null)
        {
            EndIfTrue();
        }
        else
        {
            ElseIfTrue();
            symbolTableStack.Push(new SymbolTable(topScope));
            CompileBlock(conditional.FalseBlock);
            PopScope();
            EndElseIfTrue();
        }
    }

    private void CompileCondition(Condition condition)
    {
        (string lhsLocation, DataType lhsType) = CompileExpression(condition.LHS);
        (string rhsLocation, DataType rhsType) = CompileExpression(condition.RHS);

        if (lhsType != rhsType)
        {
            throw new TranspilerException("Cannot compare string with integer!");
        }
        
        LoadMem(lhsLocation);
        LoadMem(rhsLocation);
        if (condition.Comparison == ComparisonType.Equal)
        {
            CompareEqual();
        }
        else
        {
            CompareNotEqual();
        }
    }

    private (string, DataType) CompileExpression(Expression expression)
    {
        (string, DataType)? expressionResult = CompileInnerExpression(expression, true);
        if (!expressionResult.HasValue)
        {
            throw new TranspilerException("Failed to compile expression!");
        }
        
        return expressionResult.Value;
    }

    private (string, DataType)? CompileInnerExpression(Expression expression, bool topLevel = false)
    {
        if (expression is IntegerLiteral intLiteral)
        {
            if (intLiteral.Value > 255 || intLiteral.Value < 0)
            {
                Console.Error.WriteLine("WARN: Expression includes literal outside of range [0, 255]. The value will be clamped `value = literal (mod 256)`");
            }

            byte value = (byte)NumberUtils.SafeMod(intLiteral.Value, 256);
            if (topLevel)
            {
                string id = GenerateIdentifier(DataType.Integer);
                StoreMem(id, value);
                return (id, DataType.Integer);
            }

            PushStack(value);
            return null;
        }

        if (expression is StringLiteral stringLiteral)
        {
            if (!topLevel)
            {
                throw new TranspilerException("String literals must be at the top level of an expression!");
            }
            string id = GenerateIdentifier(DataType.String);
            StoreString(id, stringLiteral.Value);
            return (id, DataType.String);
        }

        if (expression is BinaryExpression binaryExpression)
        {
            CompileInnerExpression(binaryExpression.Left);
            CompileInnerExpression(binaryExpression.Right);
            switch (binaryExpression.Op)
            {
                case BinaryExpression.Operator.Add:
                    Add();
                    break;
                case BinaryExpression.Operator.Sub:
                    Sub();
                    break;
                case BinaryExpression.Operator.Mul:
                    Multiply();
                    break;
                case BinaryExpression.Operator.Div:
                    Divide();
                    break;
            }

            if (topLevel)
            {
                string id = GenerateIdentifier(DataType.Integer);
                StorePop(id);
                return (id, DataType.Integer);
            }
            return null;
        }

        if (expression is Variable variableNode)
        {
            SymbolTable.Variable? optionalVariable = topScope.GetVariable(variableNode.Identifier);
            if (!optionalVariable.HasValue)
            {
                throw new TranspilerException("Variable \"" + variableNode.Identifier + "\" was used before being defined!");
            }
            SymbolTable.Variable variable = optionalVariable.Value;

            if (variable.Location == null)
            {
                throw new TranspilerException("Variable \"" + variableNode.Identifier + "\" was used before being initialized!");
            }

            if (topLevel)
            {
                if (variable.Type == DataType.String)
                {
                    string strLocation = CopyString(variable.Location);
                    return (strLocation, DataType.String);
                }

                LoadMemSafe(variable.Location);
                string id = GenerateIdentifier(DataType.Integer);
                StorePop(id);
                return (id, DataType.Integer);
            }

            if (variable.Type == DataType.String)
            {
                throw new TranspilerException("String variables must be at the top level of an expression!");
            }
            
            LoadMemSafe(variable.Location);
            return null;
        }

        if (expression is Input)
        {
            ReadInput();
            if (topLevel)
            {
                string id = GenerateIdentifier(DataType.Integer);
                StorePop(id);
                return (id, DataType.Integer);
            }
            return null;
        }

        if (topLevel)
        {
            throw new TranspilerException("Failed to compile expression!");
        }
        return null;
    }

    private void PopScope()
    {
        SymbolTable table = symbolTableStack.Pop();
        foreach (var symbol in table.Variables)
        {
            if(symbol.Value.Location != null)
                ClearPointer(symbol.Value.Location);
        }
    }

    private void PushStack(byte number)
    {
        BFCode += CreateNumber(number);
        if(Debug)
            BFCode += "push\n";
        IncrementStackPointer();
    }

    private void Pop(bool clear = false)
    {
        if (stackPointer < 1)
        {
            throw new StackException("Stack is too small!");
        }

        BFCode += "<";
        if (clear)
        {
            BFCode += "[-]";
        }

        stackPointer--;
    }

    private void DuplicateStack()
    {
        Pop();
        BFCode += "[->+>+<<]>>[-<<+>>]";
        if (Debug)
            BFCode += "dup\n";
        IncrementStackPointer(2);
    }

    private void Add()
    {
        Pop();
        Pop();
        BFCode += ">[-<+>]";
        if (Debug) BFCode += "add\n";
        IncrementStackPointer();
    }

    private void Sub()
    {
        Pop();
        Pop();
        BFCode += ">[-<->]";
        if (Debug) BFCode += "sub\n";
        IncrementStackPointer();
    }

    private void Multiply()
    {
        Pop();
        Pop();
        BFCode += "[>[->+>+<<]>>[-<<+>>]<<<-]>>[-<<+>>]<[-]";
        if (Debug) BFCode += "mul\n";
        IncrementStackPointer();
    }

    private void Divide()
    {
        EnsureCapacity(2);
        BFCode += "+";
        Pop();
        Pop();
        BFCode += "[->-[>+>>]>[[-<+>]+>+>>]<<<<<]>[-]>[-]>[-<<<+>>>]<<";
        if (Debug) BFCode += "div\n";
        IncrementStackPointer();
    }

    private void ReadInput()
    {
        BFCode += ",>";
        if(Debug) BFCode += "input\n";
        IncrementStackPointer();
    }

    private void Loop()
    {
        Pop();
        IncrementStackPointer();
        loopStack.Push(stackPointer);
        BFCode += "[->";
        if (Debug) BFCode += "loop\n";
    }

    private void EndLoop()
    {
        if (loopStack.Count == 0)
        {
            throw new StackException("No loop was opened!");
        }

        if (loopStack.Pop() != stackPointer)
        {
            throw new StackException("Stack must be returned to base loop state!");
        }

        BFCode += "<]";
        if(Debug) BFCode += "endloop\n";
        stackPointer--;
    }

    private void CompareEqual()
    {
        Pop();
        Pop();
        BFCode += "[->-<]+>[<->[-]]";
        if (Debug) BFCode += "compareeq\n";
        IncrementStackPointer();
    }

    private void CompareNotEqual()
    {
        Pop();
        Pop();
        BFCode += "[>-<-]>[[-]<+>]";
        if (Debug) BFCode += "compareneq\n";
        IncrementStackPointer();
    }

    private void IfTrue()
    {
        Pop();
        IncrementStackPointer(3);
        conditionalStack.Push(stackPointer);
        BFCode += "[>+>+<<-]>[<+>-]+>[>";
        if (Debug) BFCode += "ift\n";
    }

    private void EndIfTrue()
    {
        if (conditionalStack.Count == 0)
        {
            throw new StackException("No if statement was opened!");
        }

        if (conditionalStack.Pop() != stackPointer)
        {
            throw new StackException("Stack must be returned to base condition state!");
        }
        BFCode += "<[-]]<-<[-]";
        stackPointer-=3;
        if(Debug) BFCode += "endift\n";
    }

    private void ElseIfTrue()
    {
        if (conditionalStack.Count == 0)
        {
            throw new StackException("No if statement was opened!");
        }

        if (conditionalStack.Peek() != stackPointer)
        {
            throw new StackException("Stack must be returned to base condition state!");
        }

        BFCode += "<<->[-]]<[>>";
        if(Debug) BFCode += "elseift\n";
    }

    private void EndElseIfTrue()
    {
        if (conditionalStack.Count == 0)
        {
            throw new StackException("No if statement was opened!");
        }

        if (conditionalStack.Pop() != stackPointer)
        {
            throw new StackException("Stack must be returned to base condition state!");
        }

        BFCode += "<<-]<[-]";
        stackPointer-=3;
        if(Debug) BFCode += "endelseift\n";
    }

    private void IncrementStackPointer(int increment = 1)
    {
        EnsureCapacity(increment);
        stackPointer += increment;
    }

    private void EnsureCapacity(int size)
    {
        if (stackPointer + size > maxStackSize)
        {
            throw new StackException("Stack is out of memory!");
        }
    }

    private void StorePop(string identifier)
    {
        int pointer = pointers.GetValueOrDefault(identifier, heapPointer);
        if (pointerTypes.TryGetValue(identifier, out var pointerType))
        {
            if (pointerType == DataType.String)
            {
                throw new TranspilerException("Cannot store integer in string variable!");
            }
        }
        Pop();
        int distanceToHeap = pointer - stackPointer;
        string moveToHeap = ">".Repeat(distanceToHeap);
        string moveBack =  "<".Repeat(distanceToHeap);
        BFCode += "[-" + moveToHeap + "+" + moveBack + "]";
        if (Debug) BFCode += "storePop("+ identifier + ")\n";
        if (!pointers.ContainsKey(identifier))
        {
            pointers[identifier] = pointer;
            pointerSizes[identifier] = 1;
            pointerTypes[identifier] = DataType.Integer;
            heapPointer++;
        }
    }

    private void StoreMem(string identifier, byte value)
    {
        PushStack(value);
        StorePop(identifier);
    }

    private void StoreString(string identifier, string value)
    {
        int pointer;
        if (pointers.TryGetValue(identifier, out var storedPointer))
        {
            pointer = storedPointer;
            if (pointerTypes[identifier] != DataType.String)
            {
                throw new TranspilerException("Cannot store string in integer variable!");
            }
            if (pointerSizes[identifier] < value.Length)
            {
                pointerSizes.Remove(identifier);
                pointer = heapPointer;
            }
        }
        else
        {
            pointer = heapPointer;
        }

        bool additionToHeap = pointer == heapPointer;
        
        int distanceToHeap = pointer - stackPointer;
        string moveToHeap = ">".Repeat(distanceToHeap);
        BFCode += moveToHeap;
        
        // Add all but the last character
        for (int i = 0; i < value.Length - 1; i++)
        {
            char c = value[i];
            BFCode += CreateNumber((byte)c);
        }

        // Example: storing "blue"
        // start:
        // | 0 | 0 | 0 | 0 | 0 |
        //   ^ 
        // heapPtr
        // & ptr
        // & bfPtr
        
        // before last char
        // | b | l | u | 0 | 0 |
        //   ^           ^   ^ 
        //  ptr          | heapPrt
        //             bfPtr
        
        // after:
        // | b | l | u | e | 0 |
        //   ^           ^   ^
        //  ptr          | heapPtr
        //             bfPtr
        if (additionToHeap)
        {
            heapPointer += value.Length;
        }
        
        // Move to the end of the heap to add create the last character
        int lastCharToHeap = heapPointer - pointer - (value.Length - 1);
        if (!additionToHeap)
        {
            BFCode += ">".Repeat(lastCharToHeap);
        }
        BFCode += CreateNumber((byte)value[^1]) + "<";
        if (!additionToHeap)
        {
            BFCode += "[-" + "<".Repeat(lastCharToHeap) + "+" + ">".Repeat(lastCharToHeap) + "]" +
                      "<".Repeat(lastCharToHeap);
        }

        BFCode += "<".Repeat(distanceToHeap + value.Length - 1);
        if(Debug) BFCode += "storeString(" + identifier + ")\n";
        pointers[identifier] = pointer;
        pointerSizes[identifier] = value.Length;
        pointerTypes[identifier] = DataType.String;
    }


    private void LoadMem(string identifier, bool clearPointer = true)
    {
        if (!pointers.TryGetValue(identifier, out var pointer))
        {
            throw new TranspilerException("No such identifier: " + identifier);
        }

        DataType pointerType = pointerTypes[identifier];
        if (pointerType == DataType.String)
        {
            throw new TranspilerException("Cannot load string variable on to stack!");
        }
        
        int distanceToHeap = pointer - stackPointer;
        string moveToHeap = ">".Repeat(distanceToHeap);
        string moveBack =  "<".Repeat(distanceToHeap);
        BFCode += moveToHeap;
        BFCode += "[-" + moveBack + "+" + moveToHeap + "]";
        BFCode += "<".Repeat(distanceToHeap - 1);
        if(Debug) BFCode += "loadmem(" + identifier + ")\n";

        if (clearPointer)
        {
            RemovePointer(identifier);
        }
        IncrementStackPointer();
    }

    private void LoadMemSafe(string identifier)
    {
        LoadMem(identifier, false);
        DuplicateStack();
        StorePop(identifier);
    }

    private void MoveMemByte(string source, string destination)
    {
        if (!pointers.TryGetValue(source, out var sourcePointer))
        {
            throw new TranspilerException("No such identifier: " + source);
        }
        
        if (!pointers.TryGetValue(destination, out var destinationPointer))
        {
            throw new TranspilerException("No such identifier: " + destination);
        }
        
        DataType sourcePointerType = pointerTypes[source];
        if (sourcePointerType != DataType.Integer)
        {
            throw new TranspilerException("Only integer pointers can be moved!");
        }
        
        DataType destinationPointerType = pointerTypes[source];
        if (destinationPointerType != DataType.Integer)
        {
            throw new TranspilerException("Only integer pointers can be moved!");
        }
        
        int distanceToSource = sourcePointer - stackPointer;
        int distanceToDestination = destinationPointer - sourcePointer;
        
        BFCode += ">".Repeat(distanceToSource + distanceToDestination);
        BFCode += "[-]";
        string toSourceChar = distanceToDestination < 0 ? ">" : "<";
        string toDestinationChar = distanceToDestination < 0 ? "<" : ">";
        int absDistanceBetweenPtrs = Math.Abs(distanceToDestination);
        BFCode += toSourceChar.Repeat(absDistanceBetweenPtrs);
        BFCode += "[-" + toDestinationChar.Repeat(absDistanceBetweenPtrs) + "+" + toSourceChar.Repeat(absDistanceBetweenPtrs) + "]";
        BFCode += "<".Repeat(distanceToSource);
        if(Debug)  BFCode += "move(" + source + " " + destination + ")\n";
        
        RemovePointer(source);
    }

    private void ClearPointer(string identifier)
    {
        if (!pointers.TryGetValue(identifier, out var pointer))
        {
            throw new TranspilerException("No such identifier: " + identifier);
        }
        
        int pointerSize = pointerSizes[identifier];
        
        int distanceToHeap = pointer - stackPointer;
        BFCode += ">".Repeat(distanceToHeap);
        BFCode += "[-]>".Repeat(pointerSize);
        BFCode += "<".Repeat(distanceToHeap + pointerSize);
        if (Debug) BFCode += "clear(" + identifier + ")\n";
        
        RemovePointer(identifier);
    }

    private void RemovePointer(string identifier)
    {
        int pointer = pointers[identifier];
        if (heapPointer == pointer + 1)
        {
            heapPointer--;
        }
        pointers.Remove(identifier);
        pointerSizes.Remove(identifier);
        pointerTypes.Remove(identifier);
    }

    private void PrintPopByte()
    {
        Pop();
        BFCode += ".[-]";
        if (Debug) BFCode += "printpop\n";
    }

    private void PrintPopInteger()
    {
        Pop();
        EnsureCapacity(6);
        BFCode += ">>++++++++++<<[->+>-[>+>>]>[+[-<+>]>+>>]<<<<<<]>>[-]>>>++++++++++<[->-[>+>>]>[+[-<+>]>+>>]<<<<<]>[-]>>[>++++++[-<++++++++>]<.<<+>+>[-]]<[<[->-<]++++++[->++++++++<]>.[-]]<<++++++[-<++++++++>]<.[-]<<[-<+>]<[-]";
        if(Debug)  BFCode += "printint\n";
    }

    private void PrintString(string identifier)
    {
        if (!pointers.TryGetValue(identifier, out var pointer))
        {
            throw new TranspilerException("No such identifier: " + identifier);
        }
        
        DataType pointerType = pointerTypes[identifier];
        if (pointerType != DataType.String)
        {
            throw new TranspilerException("Identifier points to integer not string!");
        }

        int stringLen = pointerSizes[identifier];
        
        int distanceToHeap = pointer - stackPointer;
        string moveToHeap = ">".Repeat(distanceToHeap);
        
        BFCode += moveToHeap;
        BFCode += ".[-]>".Repeat(stringLen);
        BFCode += "<".Repeat(stringLen + distanceToHeap);
        
        RemovePointer(identifier);
        
        if(Debug) BFCode += "printstring(" + identifier + ")\n";
    }

    private string CopyString(string source)
    {
        if (!pointers.TryGetValue(source, out var sourcePointer))
        {
            throw new TranspilerException("No such identifier: " + source);
        }

        if (pointerTypes[source] != DataType.String)
        {
            throw new TranspilerException("Cannot copy non string object!");
        }
        
        int sourceSize = pointerSizes[source];
        
        int destinationPointer = heapPointer;

        int distanceToHeap = sourcePointer - stackPointer;
        int distanceToDestination = destinationPointer - sourcePointer;
        string toSource = "<".Repeat(distanceToDestination);
        string toDestination = ">".Repeat(distanceToDestination);
        BFCode += ">".Repeat(distanceToHeap);
        BFCode += ("[-" + toDestination + "+>+<" + toSource + "]" + toDestination + ">[-<" + toSource + "+>" + toDestination + "]" + toSource).Repeat(sourceSize);
        BFCode += "<".Repeat(distanceToHeap + sourceSize);
        
        if(Debug) BFCode += "copystr(" + sourcePointer + ")\n";
        
        heapPointer += sourceSize;
        
        string destination = GenerateIdentifier(DataType.String);
        
        pointers[destination] = destinationPointer;
        pointerSizes[destination] = sourceSize;
        pointerTypes[destination] = DataType.String;

        return destination;
    }

    private string GenerateIdentifier(DataType dataType)
    {
        return "_" + dataType switch
        {
            DataType.String => "s",
            DataType.Integer => "i",
            _ => "x"
        } + symbolTableStack.Count + "_" + identifierIndex++;
    }

    public string GetCode()
    {
        if (loopStack.Count != 0)
        {
            throw new Exception("Loop stack is not empty!");
        }

        return BFCode;
    }

    private string CreateNumber(byte number)
    {
        if (number < 5)
        {
            return "+".Repeat(number) + ">";
        }
        int nearestSquare = (int)Math.Round(Math.Sqrt(number));
        int offset = number - nearestSquare * nearestSquare;

        string numberGen = offset >= 0 ? new String('+', offset) : new String('-', -offset);
        numberGen += ">";
        numberGen += new String('+', nearestSquare);
        numberGen += "[<";
        numberGen += new String('+', nearestSquare);
        numberGen += ">-]";
        return numberGen;
    }
}