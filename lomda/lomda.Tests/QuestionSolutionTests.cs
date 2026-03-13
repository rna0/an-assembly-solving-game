using System.Collections.Generic;
using lomda.Models;
using lomda.Vm;
using Xunit;

namespace lomda.Tests;

public class QuestionSolutionTests
{
    private static List<Opcode> ParseProgram(string program)
    {
        var opcodes = new List<Opcode>();
        foreach (string token in program.Split(','))
        {
            string display = token.Trim() switch
            {
                "PULL" => "PULL",
                "PUSH" => "PUSH",
                "LOOP" => "LOOP",
                "ELOOP" => "ELOOP",
                "INC" => "INC",
                "DEC" => "DEC",
                "MOV_AB" => "MOV A B",
                "MOV_BA" => "MOV B A",
                "MOV_AC" => "MOV A C",
                "MOV_CA" => "MOV C A",
                "ADD" => "ADD",
                "SUB" => "SUB",
                "MUL" => "MUL",
                "DIV" => "DIV",
                "FINISH" => "FINISH",
                _ => throw new KeyNotFoundException($"Unknown opcode: {token.Trim()}")
            };
            Assert.True(OpcodeExtensions.TryParseDisplay(display, out Opcode opcode),
                $"Failed to parse opcode: {display}");
            opcodes.Add(opcode);
        }
        return opcodes;
    }

    private static void RunAndAssert(int[] stack, int a, int b, int c,
        string solution, string program, int expectedLines)
    {
        var question = new Question(stack, a, b, c, "", solution, expectedLines, System.Array.Empty<string>());
        var vm = new AssemblyVm();
        vm.Reset(question);

        var opcodes = ParseProgram(program);
        Assert.Equal(expectedLines, opcodes.Count);

        VmResult result = vm.Execute(opcodes);
        Assert.True(result.Success, $"VM execution failed: {result.ErrorMessage}");

        var (success, error) = vm.CheckSolution(solution, result);
        Assert.True(success, $"Solution check failed: {error ?? "mismatch"}");
    }

    [Fact]
    public void Q01_StackSum10()
    {
        RunAndAssert([2, 3, 1, 4], 0, 0, 0, "S=10",
            "PULL,MOV_AB,PULL,ADD,PULL,ADD,PULL,ADD,MOV_BA,PUSH,FINISH", 11);
    }

    [Fact]
    public void Q02_A15_B15()
    {
        RunAndAssert([2, 4, 3, 1], 0, 0, 0, "A=15 B=15",
            "PULL,PULL,MOV_AB,PULL,MUL,PULL,ADD,INC,MOV_BA,MOV_AC,ADD,MOV_BA,FINISH", 13);
    }

    [Fact]
    public void Q03_PullToB()
    {
        RunAndAssert([5], 0, 0, 0, "B=5",
            "PULL,FINISH", 2);
    }

    [Fact]
    public void Q04_PullMoveToA()
    {
        RunAndAssert([7], 0, 0, 0, "A=7",
            "PULL,MOV_AB,FINISH", 3);
    }

    [Fact]
    public void Q05_AddTwoValues()
    {
        RunAndAssert([3, 5], 0, 0, 0, "A=8",
            "PULL,MOV_AB,PULL,ADD,FINISH", 5);
    }

    [Fact]
    public void Q06_SubtractValues()
    {
        RunAndAssert([3, 10], 0, 0, 0, "A=7",
            "PULL,MOV_AB,PULL,SUB,FINISH", 5);
    }

    [Fact]
    public void Q07_MultiplyValues()
    {
        RunAndAssert([4, 3], 0, 0, 0, "A=12",
            "PULL,MOV_AB,PULL,MUL,FINISH", 5);
    }

    [Fact]
    public void Q08_AddAndPush()
    {
        RunAndAssert([3, 7], 0, 0, 0, "S=10",
            "PULL,MOV_AB,PULL,ADD,MOV_BA,PUSH,FINISH", 7);
    }

    [Fact]
    public void Q09_IncrementC()
    {
        RunAndAssert([], 0, 0, 0, "C=3",
            "INC,INC,INC,FINISH", 4);
    }

    [Fact]
    public void Q10_DecrementC()
    {
        RunAndAssert([], 0, 0, 5, "C=2",
            "DEC,DEC,DEC,FINISH", 4);
    }

    [Fact]
    public void Q11_AddWithInitialA()
    {
        RunAndAssert([5], 10, 0, 0, "A=15",
            "PULL,ADD,FINISH", 3);
    }

    [Fact]
    public void Q12_DivideWithInitialA()
    {
        RunAndAssert([4], 20, 0, 0, "A=5",
            "PULL,DIV,FINISH", 3);
    }

    [Fact]
    public void Q13_CopyAToBC()
    {
        RunAndAssert([], 5, 0, 0, "B=5 C=5",
            "MOV_BA,MOV_CA,FINISH", 3);
    }

    [Fact]
    public void Q14_DoubleValue()
    {
        RunAndAssert([6], 0, 0, 0, "A=12",
            "PULL,MOV_AB,ADD,FINISH", 4);
    }

    [Fact]
    public void Q15_MultiplyAndKeepB()
    {
        RunAndAssert([2, 3], 0, 0, 0, "A=6 B=2",
            "PULL,MOV_AB,PULL,MUL,FINISH", 5);
    }

    [Fact]
    public void Q16_SubtractLarger()
    {
        RunAndAssert([5, 12], 0, 0, 0, "A=7",
            "PULL,MOV_AB,PULL,SUB,FINISH", 5);
    }

    [Fact]
    public void Q17_LoopAdd()
    {
        RunAndAssert([3], 0, 0, 3, "A=9",
            "PULL,LOOP,ADD,ELOOP,FINISH", 5);
    }

    [Fact]
    public void Q18_LoopSumAll()
    {
        RunAndAssert([1, 2, 3, 4], 0, 0, 4, "A=10",
            "LOOP,PULL,ADD,ELOOP,FINISH", 5);
    }

    [Fact]
    public void Q19_PushThreeTimes()
    {
        RunAndAssert([], 0, 5, 0, "S=5 S=5 S=5",
            "PUSH,PUSH,PUSH,FINISH", 4);
    }

    [Fact]
    public void Q20_LoopMultiply()
    {
        RunAndAssert([2], 1, 0, 3, "A=8",
            "PULL,LOOP,MUL,ELOOP,FINISH", 5);
    }

    [Fact]
    public void Q21_AddAndDivide()
    {
        RunAndAssert([2, 6, 10], 0, 0, 0, "A=8",
            "PULL,MOV_AB,PULL,ADD,PULL,DIV,FINISH", 7);
    }

    [Fact]
    public void Q22_MultiplyWithInitialA()
    {
        RunAndAssert([3], 10, 0, 0, "A=30",
            "PULL,MUL,FINISH", 3);
    }
}
