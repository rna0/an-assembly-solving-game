using System;
using System.Collections.Generic;
using System.Linq;
using lomda.Models;

namespace lomda.Vm;

public class AssemblyVm
{
    private Stack<int> _stack = new();
    private int _a, _b, _c, _ip;

    public void Reset(Question question)
    {
        _stack.Clear();
        foreach (int val in question.Stack)
            _stack.Push(val);
        _a = question.A;
        _b = question.B;
        _c = question.C;
        _ip = 0;
    }

    public VmResult Execute(IReadOnlyList<Opcode> program)
    {
        int loop = 0;
        int len = program.Count;

        while (_ip < len)
        {
            switch (program[_ip])
            {
                case Opcode.Push:
                    _stack.Push(_b);
                    break;
                case Opcode.Pull:
                    if (_stack.Count == 0)
                        return new VmResult(false, "Whoa! You tried to PULL from an empty stack — there's nothing left to grab!", Array.Empty<int>(), _a, _b, _c);
                    _b = _stack.Pop();
                    break;
                case Opcode.Loop:
                    loop = _ip;
                    break;
                case Opcode.Eloop:
                    if (_c > 1)
                    {
                        _ip = loop;
                        _c--;
                    }
                    break;
                case Opcode.Inc:
                    ++_c;
                    break;
                case Opcode.Dec:
                    --_c;
                    break;
                case Opcode.MovAB:
                    _a = _b;
                    break;
                case Opcode.MovBA:
                    _b = _a;
                    break;
                case Opcode.MovAC:
                    _a = _c;
                    break;
                case Opcode.MovCA:
                    _c = _a;
                    break;
                case Opcode.Add:
                    _a += _b;
                    break;
                case Opcode.Sub:
                    _a -= _b;
                    break;
                case Opcode.Mul:
                    _a *= _b;
                    break;
                case Opcode.Div:
                    if (_b != 0)
                        _a /= _b;
                    break;
                case Opcode.Finish:
                    return new VmResult(true, null, _stack.ToArray(), _a, _b, _c);
            }
            _ip++;
        }

        // Ran off the end without FINISH
        return new VmResult(false, "Hold on! Your program ended without a FINISH — seal the deal!", _stack.ToArray(), _a, _b, _c);
    }

    public (bool Success, string? Error) CheckSolution(string solution, VmResult result)
    {
        // Copy stack for non-destructive checking
        var stackCopy = new Stack<int>(result.Stack.Reverse());

        foreach (string part in solution.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] kv = part.Split('=');
            if (kv.Length != 2 || !int.TryParse(kv[1], out int expected))
                return (false, $"Invalid solution format: '{part}'");

            switch (kv[0])
            {
                case "S":
                    if (stackCopy.Count == 0 || stackCopy.Pop() != expected)
                        return (false, null);
                    break;
                case "A":
                    if (result.A != expected)
                        return (false, null);
                    break;
                case "B":
                    if (result.B != expected)
                        return (false, null);
                    break;
                case "C":
                    if (result.C != expected)
                        return (false, null);
                    break;
                default:
                    return (false, $"Unknown variable: '{kv[0]}'");
            }
        }

        return (true, null);
    }
}
