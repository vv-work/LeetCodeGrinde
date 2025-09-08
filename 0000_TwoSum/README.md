# TwoSum (C#)

This folder contains a C# version of the classic Two Sum problem with no implementation provided, plus an xUnit test suite with many LeetCode-style cases.

## Problem Signature

- Namespace: `TwoSum`
- Class: `Solution`
- Method: `int[] TwoSum(int[] nums, int target)`
- File to implement: `src/TwoSum/TwoSumSolver.cs`

Return the indices of the two numbers such that they add up to `target`. Use two distinct indices; input has at least one valid pair (LeetCode-style assumption). The tests accept any valid pair when multiple exist.

## Layout

- `src/TwoSum/TwoSum.csproj` — Class library (no solution implemented)
- `src/TwoSum/TwoSumSolver.cs` — Stub with `throw new NotImplementedException()`
- `tests/TwoSum.Tests/TwoSum.Tests.csproj` — xUnit test project
- `tests/TwoSum.Tests/TwoSumTests.cs` — Many varied test cases
- `tests/TwoSum.Tests/TestHelpers.cs` — Result validation helper

## Run Unit Tests

Prerequisites: .NET SDK 8.0 or later (`dotnet --version`).

From the repository root (this folder):

1) Restore packages

```
dotnet restore tests/TwoSum.Tests/TwoSum.Tests.csproj
```

2) Run tests

```
dotnet test tests/TwoSum.Tests/TwoSum.Tests.csproj
```

Tip: After you implement `Solution.TwoSum`, re-run `dotnet test` to verify. The tests intentionally allow any correct pair of indices for cases with multiple solutions.

## Notes

- The validation helper checks:
  - Result length is 2
  - Indices are in range and distinct
  - `nums[i] + nums[j] == target` (checked using `long` to avoid overflow issues)
- No solution is provided; you must implement the method to make tests pass.
