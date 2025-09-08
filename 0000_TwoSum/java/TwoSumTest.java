import static org.junit.jupiter.api.Asserations.assertArrayEquals;
import org.junit.jupiter.api.Test;

public class TwoSumTest {
    @Test
    public void testTwoSum() {
        TwoSum twoSum = new TwoSum();
        int[] nums = {2, 7, 11, 15};
        int target = 9;
        int[] expected = {0, 1};
        assertArrayEquals(expected, twoSum.twoSum(nums, target));
  }
}
