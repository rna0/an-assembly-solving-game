using System.Collections.Generic;

namespace lomda.Models;

public record VmResult(
    bool Success,
    string? ErrorMessage,
    IReadOnlyList<int> Stack,
    int A,
    int B,
    int C);
