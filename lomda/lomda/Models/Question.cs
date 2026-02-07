using System.Collections.Generic;

namespace lomda.Models;

public record Question(
    IReadOnlyList<int> Stack,
    int A,
    int B,
    int C,
    string Text,
    string Solution,
    int OptimalLines,
    IReadOnlyList<string> Steps);
