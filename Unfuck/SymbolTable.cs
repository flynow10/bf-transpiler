using System.Diagnostics.CodeAnalysis;
using brainfuck_transpiler.Unfuck.AST;

namespace brainfuck_transpiler.Unfuck;

public class SymbolTable(SymbolTable? parent = null)
{
    public SymbolTable? Parent = parent;
    public Dictionary<string, Variable> Variables = new();
    
    public Variable this[string name] => Variables[name];

    public Variable? GetVariable(string name)
    {
        if (Variables.TryGetValue(name, out var variable))
        {
            return variable;
        }

        if (Parent != null)
        {
            return Parent.GetVariable(name);
        }

        return null;
    }

    public bool TryGetVariable(string name, out Variable variable)
    {

        if (Variables.TryGetValue(name, out variable))
        {
            return true;
        }

        if (Parent != null)
        {
            return Parent.TryGetVariable(name, out variable);
        }
        
        return false;
    }

    public bool SetVariable(string name, Variable variable)
    {
        if (Variables.ContainsKey(name))
        {
            Variables[name] = variable;
            return true;
        }

        if (Parent != null)
        {
            return SetVariable(name, variable);
        }

        return false;
    }

    public bool HasVariable(string name)
    {
        if (Variables.ContainsKey(name))
        {
            return true;
        }

        if (Parent != null)
        {
            return Parent.HasVariable(name);
        }
        return false;
    }

    public record struct Variable(string Id, DataType Type, string? Location);
}