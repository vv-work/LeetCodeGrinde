using Xunit;

namespace TwoSum.Tests;

internal static class TwoSumAssert
{
    public static void ValidPair(int[] nums, int target, int[] result)
    {
        Assert.NotNull(result);
        Assert.Equal(2, result.Length);

        int i = result[0];
        int j = result[1];

        Assert.InRange(i, 0, nums.Length - 1);
        Assert.InRange(j, 0, nums.Length - 1);
        Assert.NotEqual(i, j);

        long sum = (long)nums[i] + nums[j];
        Assert.Equal((long)target, sum);
    }
}

