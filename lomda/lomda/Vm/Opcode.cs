using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace lomda.Vm;

public enum Opcode
{
    Push,
    Pull,
    Loop,
    Eloop,
    Inc,
    Dec,
    MovAB,
    MovBA,
    MovAC,
    MovCA,
    Add,
    Sub,
    Mul,
    Div,
    Finish
}

public static class OpcodeExtensions
{
    private static readonly Dictionary<Opcode, string> DisplayNames = new()
    {
        [Opcode.Push]   = "PUSH",
        [Opcode.Pull]   = "PULL",
        [Opcode.Loop]   = "LOOP",
        [Opcode.Eloop]  = "ELOOP",
        [Opcode.Inc]    = "INC",
        [Opcode.Dec]    = "DEC",
        [Opcode.MovAB]  = "MOV A B",
        [Opcode.MovBA]  = "MOV B A",
        [Opcode.MovAC]  = "MOV A C",
        [Opcode.MovCA]  = "MOV C A",
        [Opcode.Add]    = "ADD",
        [Opcode.Sub]    = "SUB",
        [Opcode.Mul]    = "MUL",
        [Opcode.Div]    = "DIV",
        [Opcode.Finish] = "FINISH",
    };

    private static readonly Dictionary<string, Opcode> ReverseLookup;

    static OpcodeExtensions()
    {
        ReverseLookup = new Dictionary<string, Opcode>();
        foreach (var kvp in DisplayNames)
            ReverseLookup[kvp.Value] = kvp.Key;
    }

    public static string ToDisplayString(this Opcode opcode) => DisplayNames[opcode];

    public static bool TryParseDisplay(string display, [NotNullWhen(true)] out Opcode result)
    {
        return ReverseLookup.TryGetValue(display, out result);
    }

    public static Opcode ParseFromInstruction(string instruction)
    {
        // Instructions are formatted as "0000 OPCODE"
        string display = instruction.Length > 5 ? instruction[5..] : instruction;
        if (ReverseLookup.TryGetValue(display, out var opcode))
            return opcode;
        throw new KeyNotFoundException($"Unknown opcode in instruction: '{instruction}'");
    }
}
