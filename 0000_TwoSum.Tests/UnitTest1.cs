using _0000_TwoSum;

namespace _0000_TwoSum.Tests;

public class Tests
{
    private Solution solution;

    [SetUp]
    public void Setup()
    {
        solution = new Solution();
    }

    [Test]
    public void TwoSum_BasicCase_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [2, 7, 11, 15];
        int target = 9;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 0, 1 }));
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }

    [Test]
    public void TwoSum_TargetAtEnd_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [3, 2, 4];
        int target = 6;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 1, 2 }));
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }

    [Test]
    public void TwoSum_SameNumbers_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [3, 3];
        int target = 6;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 0, 1 }));
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }

    [Test]
    public void TwoSum_NegativeNumbers_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [-1, -2, -3, -4, -5];
        int target = -8;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 2, 4 }));
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }

    [Test]
    public void TwoSum_MixedPositiveNegative_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [-3, 4, 3, 90];
        int target = 0;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 0, 2 }));
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }

    [Test]
    public void TwoSum_LargeNumbers_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [1000000, 2000000, 3000000];
        int target = 5000000;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 1, 2 }));
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }

    [Test]
    public void TwoSum_ZeroInArray_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [0, 4, 3, 0];
        int target = 0;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 0, 3 }));
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }

    [Test]
    public void TwoSum_FirstAndLastElement_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [1, 5, 8, 2, 9];
        int target = 10;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 0, 4 }));
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }

    [Test]
    public void TwoSum_ConsecutiveElements_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [1, 2, 3, 4, 5];
        int target = 5;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 1, 2 }));
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }

    [Test]
    public void TwoSum_LargeArray_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];
        int target = 25;
        
        // Act
        int[] result = solution.TwoSum(nums, target);
        
        // Assert
        Assert.That(result, Is.EqualTo(new int[] { 9, 14 })); // nums[9] = 10, nums[14] = 15
        Assert.That(nums[result[0]] + nums[result[1]], Is.EqualTo(target));
    }
}