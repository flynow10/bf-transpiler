using System.Text.RegularExpressions;

namespace brainfuck_transpiler.Brainfuck;

public class BrainfuckParser
{
  public const int MEMORY_SIZE = 1 << 16;
  private byte[] memory = new byte[MEMORY_SIZE];
  private int memPointer;

  private string code;
  private int codePointer;

  private Stack<int> loops = new();

  public BrainfuckParser()
  {
    code = string.Empty;
  }

  public string Execute(bool resetMem = true)
  {
    if (resetMem)
    {
      ResetMemory();
    }

    string output = string.Empty;

    while (codePointer < code.Length)
    {
      output += ExecuteInstruction();
    }
    return output;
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
        break;
    }

    return string.Empty;
  }

  private void EnterLoop()
  {
    codePointer++;
    loops.Push(codePointer);
  }

  private void ExitLoop()
  {
    if (loops.Count == 0)
    {
      throw new BrainfuckException("Tried to close loop without opening one!");
    }

    if (GetMemory() == 0)
    {
      loops.Pop();
      codePointer++;
    }
    else
    {
      codePointer = loops.Peek();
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

  public bool LoadCode(string code)
  {
    this.code = FormatCode(code);
    codePointer = 0;
    return true;
  }

  private string FormatCode(string code)
  {
    return Regex.Replace(
      code,
      @"[^\[\]\+\-\,\.<>]",
      "",
      RegexOptions.Multiline | RegexOptions.IgnoreCase
    );
  }
}