using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using lomda.Vm;

namespace lomda.Services;

public class InstructionListManager
{
    public ObservableCollection<string> Instructions { get; } = new();

    public void AddInstruction(Opcode opcode)
    {
        Instructions.Add(Instructions.Count.ToString("D4") + " " + opcode.ToDisplayString());
    }

    public void DeleteSelected(IEnumerable<string> selectedItems)
    {
        foreach (var item in selectedItems.ToList())
            Instructions.Remove(item);
        Renumber();
    }

    public int MoveItem(int currentIndex, int direction)
    {
        int newIndex = currentIndex + direction;
        if (newIndex < 0 || newIndex >= Instructions.Count)
            return currentIndex;

        string selected = Instructions[currentIndex];
        Instructions.RemoveAt(currentIndex);
        Instructions.Insert(newIndex, selected);
        Renumber();
        return newIndex;
    }

    public List<Opcode> ToOpcodeList()
    {
        return Instructions.Select(OpcodeExtensions.ParseFromInstruction).ToList();
    }

    public List<string> TakeSnapshot()
    {
        return Instructions.ToList();
    }

    public void RestoreSnapshot(List<string>? snapshot)
    {
        Instructions.Clear();
        if (snapshot == null) return;
        foreach (var item in snapshot)
            Instructions.Add(item);
    }

    public void Clear()
    {
        Instructions.Clear();
    }

    private void Renumber()
    {
        for (int i = 0; i < Instructions.Count; i++)
            Instructions[i] = i.ToString("D4") + Instructions[i][4..];
    }
}
