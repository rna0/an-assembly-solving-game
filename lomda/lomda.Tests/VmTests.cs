using System.Collections.Generic;
using lomda.Models;
using lomda.Vm;
using Xunit;

namespace lomda.Tests;

public class VmTests
{
    private static Question MakeQuestion(int[] stack, int a = 0, int b = 0, int c = 0)
        => new(stack, a, b, c, "", "", 0, System.Array.Empty<string>());

    [Fact]
    public void PullFromEmptyStack_ReturnsError()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([]));

        var result = vm.Execute([Opcode.Pull]);

        Assert.False(result.Success);
        Assert.Contains("PULL", result.ErrorMessage);
        Assert.Contains("empty stack", result.ErrorMessage);
    }

    [Fact]
    public void NoFinish_ReturnsError()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([5]));

        var result = vm.Execute([Opcode.Pull]);

        Assert.False(result.Success);
        Assert.Contains("without a FINISH", result.ErrorMessage);
    }

    [Fact]
    public void EmptyProgram_ReturnsError()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([]));

        var result = vm.Execute([]);

        Assert.False(result.Success);
        Assert.Contains("without a FINISH", result.ErrorMessage);
    }

    [Fact]
    public void FinishOnly_ReturnsInitialState()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([1, 2, 3], a: 10, b: 20, c: 30));

        var result = vm.Execute([Opcode.Finish]);

        Assert.True(result.Success);
        Assert.Equal(10, result.A);
        Assert.Equal(20, result.B);
        Assert.Equal(30, result.C);
    }

    [Fact]
    public void DivByZero_IsSkipped()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([], a: 42, b: 0));

        var result = vm.Execute([Opcode.Div, Opcode.Finish]);

        Assert.True(result.Success);
        Assert.Equal(42, result.A);
    }

    [Fact]
    public void PushAndPull_RoundTrips()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([], b: 7));

        var result = vm.Execute([Opcode.Push, Opcode.Pull, Opcode.Finish]);

        Assert.True(result.Success);
        Assert.Equal(7, result.B);
    }

    [Fact]
    public void LoopWithC1_ExecutesBodyOnce()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([], a: 1, b: 2, c: 1));

        // LOOP, MUL, ELOOP, FINISH — with C=1, loop body runs once (ELOOP doesn't jump back)
        var result = vm.Execute([Opcode.Loop, Opcode.Mul, Opcode.Eloop, Opcode.Finish]);

        Assert.True(result.Success);
        Assert.Equal(2, result.A); // 1 * 2 = 2
    }

    [Fact]
    public void LoopWithC0_ExecutesBodyOnce()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([], a: 5, b: 3, c: 0));

        // C=0, so ELOOP condition (C > 1) is false, body runs once
        var result = vm.Execute([Opcode.Loop, Opcode.Add, Opcode.Eloop, Opcode.Finish]);

        Assert.True(result.Success);
        Assert.Equal(8, result.A); // 5 + 3 = 8
    }

    [Fact]
    public void CheckSolution_StackOrder()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([]));

        // Push 1 then 2; stack top is 2
        var result = vm.Execute([
            Opcode.Inc,   // C=1
            Opcode.MovAC, // A=1
            Opcode.MovBA, // B=1
            Opcode.Push,  // push 1
            Opcode.Inc,   // C=2
            Opcode.MovAC, // A=2
            Opcode.MovBA, // B=2
            Opcode.Push,  // push 2
            Opcode.Finish
        ]);

        Assert.True(result.Success);
        // Top of stack is 2, then 1
        var (s1, _) = vm.CheckSolution("S=2 S=1", result);
        Assert.True(s1);

        // Wrong order should fail
        var (s2, _) = vm.CheckSolution("S=1 S=2", result);
        Assert.False(s2);
    }

    [Fact]
    public void Reset_ClearsState()
    {
        var vm = new AssemblyVm();
        vm.Reset(MakeQuestion([10], a: 5, b: 3, c: 7));

        var result = vm.Execute([Opcode.Finish]);

        Assert.True(result.Success);
        Assert.Equal(5, result.A);
        Assert.Equal(3, result.B);
        Assert.Equal(7, result.C);

        // Reset with different values
        vm.Reset(MakeQuestion([], a: 0, b: 0, c: 0));
        var result2 = vm.Execute([Opcode.Finish]);

        Assert.True(result2.Success);
        Assert.Equal(0, result2.A);
        Assert.Equal(0, result2.B);
        Assert.Equal(0, result2.C);
    }
}
