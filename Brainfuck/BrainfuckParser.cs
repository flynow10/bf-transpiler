using System.Text.RegularExpressions;
using brainfuck_transpiler.Unfuck;
using brainfuck_transpiler.Utils;

namespace brainfuck_transpiler.Brainfuck;

public class BrainfuckParser
{
    public const int MEMORY_SIZE = 1 << 16;
    private byte[] memory = new byte[MEMORY_SIZE];
    private int memPointer;

    private string code;
    private int codePointer;

    private Dictionary<int, int> forwardLoops = new();
    private Dictionary<int, int> reverseLoops = new();
    
    private Stream inputStream;
    
    public bool Debug;

    public BrainfuckParser(Stream inputStream, bool debug = false)
    {
        Debug = debug;
        code = string.Empty;
        this.inputStream = inputStream;
    }

    public string Execute(bool resetMem = true)
    {
        if (resetMem)
        {
            ResetMemory();
        }

        FindLoops();

        string output = string.Empty;

        while (codePointer < code.Length)
        {
            output += ExecuteInstruction();
        }

        return output;
    }

    private void FindLoops()
    {
        forwardLoops.Clear();
        reverseLoops.Clear();

        Stack<int> loops = new Stack<int>();
        for (int i = 0; i < code.Length; i++)
        {
            char instr = code[i];
            if (instr == '[')
            {
                loops.Push(i);
            }

            if (instr == ']')
            {
                if (loops.Count == 0)
                {
                    throw new BrainfuckException("Tried to close loop without opening one!");
                }

                int start = loops.Pop();
                forwardLoops.Add(start, i + 1);
                reverseLoops.Add(i, start + 1);
            }
        }

        if (loops.Count != 0)
        {
            throw new BrainfuckException("Opened a loop without closing it!");
        }
    }

    private string ExecuteInstruction()
    {
        char instr = code[codePointer];

        switch (instr)
        {
            case '[':
                EnterLoop();
                break;
            case ']':
                ExitLoop();
                break;
            case '+':
                Add();
                break;
            case '-':
                Sub();
                break;
            case '<':
                ShiftLeft();
                break;
            case '>':
                ShiftRight();
                break;
            case '.':
                return PrintChar();
            case ',':
                ReadInput();
                break;
            case '\n':
                codePointer++;
                if(Debug)
                    PrintDebug();
                break;
        }

        return string.Empty;
    }

    private void EnterLoop()
    {
        if (GetMemory() == 0)
        {
            codePointer = forwardLoops[codePointer];
        }
        else
        {
            codePointer++;
        }
    }

    private void ExitLoop()
    {
        if (GetMemory() == 0)
        {
            codePointer++;
        }
        else
        {
            codePointer = reverseLoops[codePointer];
        }
    }

    private void Add()
    {
        memory[memPointer]++;
        codePointer++;
    }

    private void Sub()
    {
        memory[memPointer]--;
        codePointer++;
    }

    private void PrintDebug()
    {
        Console.WriteLine("Stack:");
        Console.WriteLine(GetMemoryAsString());
        Console.WriteLine("Heap:");
        Console.WriteLine(GetMemoryAsString(Transpiler.HeapStart));
        string[] lines = code.Split("\n");
        int length = lines[0].Length + 1;
        for (int i = 1; i < lines.Length; i++)
        {
            if (length + lines[i].Length + 1 > codePointer)
            {
                Console.WriteLine(lines[i-1]);
                break;
            }
            length += lines[i].Length + 1;
        }
        Console.WriteLine();
    }

    private void ShiftLeft()
    {
        if (memPointer == 0)
        {
            memPointer = MEMORY_SIZE - 1;
        }
        else
        {
            memPointer--;
        }

        codePointer++;
    }

    private void ShiftRight()
    {
        memPointer = (memPointer + 1) % MEMORY_SIZE;
        codePointer++;
    }

    private string PrintChar()
    {
        string printChar = ((char)GetMemory()).ToString();
        codePointer++;
        return printChar;
    }

    private void ReadInput()
    {
        if (inputStream.CanRead)
        {
            memory[memPointer] = (byte)inputStream.ReadByte();
            codePointer++;
        }
        else
        {
            throw new BrainfuckException("Input stream is not readable!");
        }
    }

    private void ResetMemory()
    {
        memory = new byte[MEMORY_SIZE];
        memPointer = 0;
    }

    private byte GetMemory() => memory[memPointer];

    public bool LoadFile(string filePath)
    {
        String fileText = FileUtils.LoadFile(filePath);
        return LoadCode(fileText);
    }

    public bool LoadCode(string text)
    {
        code = FormatCode(text);
        codePointer = 0;
        return true;
    }

    private string FormatCode(string text)
    {
        string noShebang = Regex.Replace(text, @"\#\![^\n]+\n", "");
        return Regex.Replace(
            noShebang,
            @"[^\[\]\+\-\,\.<>\n]",
            "",
            RegexOptions.Multiline | RegexOptions.IgnoreCase
        );
    }

    public string GetMemoryAsString(int address = 0, int count = 10)
    {
        string output = string.Empty;
        output += "+---".Repeat(count) + "+\n";
        for (int i = 0; i < count; i++)
        {
            output += '|' + memory[address + i].ToString().PadLeft(2, ' ').PadRight(3, ' ');
        }

        output += "|\n" + "+---".Repeat(count) + "+\n";
        for (int i = 0; i < count; i++)
        {
            if (memPointer == address + i)
            {
                output += "  ^ ";
            }
            else
            {
                output += (address + i).ToString("X").PadLeft(2, ' ').PadRight(3, ' ').PadLeft(4, ' ');
            }
        }

        return output;
    }
}