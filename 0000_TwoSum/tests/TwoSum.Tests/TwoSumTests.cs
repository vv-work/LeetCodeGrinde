using Xunit;

namespace TwoSum.Tests;

public class TwoSumTests
{
    [Fact]
    public void Example_Canonical()
    {
        var nums = new[] { 2, 7, 11, 15 };
        var target = 9;
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void Duplicates_Basic()
    {
        var nums = new[] { 3, 3 };
        var target = 6;
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void ContainsNegatives_AllNegativeTarget()
    {
        var nums = new[] { -1, -2, -3, -4, -5 };
        var target = -8; // -3 + -5
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void MixedSigns_PositiveTarget()
    {
        var nums = new[] { 1, -2, 3, 4 };
        var target = 2; // -2 + 4
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void MultipleSolutions_AcceptsAnyValidPair()
    {
        var nums = new[] { 1, 2, 3, 4, 5 };
        var target = 6; // (1,5) or (2,4)
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void RepeatedZeros()
    {
        var nums = new[] { 0, 4, 3, 0 };
        var target = 0; // 0 + 0
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void LargeNumbers_NoOverflowInCheck()
    {
        var nums = new[] { 1_000_000_000, 123_456_789, -50, 42 };
        var target = 1_123_456_789; // 1_000_000_000 + 123_456_789
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void PairAtBeginning()
    {
        var nums = new[] { 10, -4, 6, 3, 8 };
        var target = 16; // 10 + 6 (indices 0,2)
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void PairAtEnd()
    {
        var nums = new[] { 9, 1, 2, 7, 11 };
        var target = 18; // 7 + 11 (indices 3,4)
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void ManyDuplicates_MultipleValidPairs()
    {
        var nums = new[] { 5, 5, 5, 5, 5 };
        var target = 10; // any two distinct indices
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void NegativesSumToNegative()
    {
        var nums = new[] { -3, 4, 9, 90, -6 };
        var target = -9; // -3 + -6
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void LargerArray_PerformanceSanity()
    {
        var size = 2000;
        var nums = new int[size];
        for (int i = 0; i < size; i++) nums[i] = i; // 0..1999
        var target = 1998; // 999 + 999 would be same index, but we want two distinct: 999 + 999 not allowed
        // choose 999 + 999 not allowed, so adjust to 1999 -> 999 + 1000
        target = 1999;
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }

    [Fact]
    public void SinglePossiblePair_AmidDistractors()
    {
        var nums = new[] { 8, 1, 3, 12, 7, 9, 4 };
        var target = 16; // 7 + 9 only
        var result = Solution.TwoSum(nums, target);
        TwoSumAssert.ValidPair(nums, target, result);
    }
}

