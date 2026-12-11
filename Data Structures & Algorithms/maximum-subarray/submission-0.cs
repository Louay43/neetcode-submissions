// LeetCode 53: Maximum Subarray.
// Time: O(n), where n is the number of elements.
// Extra space: O(1).
public class Solution {
    public int MaxSubArray(int[] nums) {
        int currentSum = nums[0];
        int bestSum = nums[0];

        for (int i = 1; i < nums.Length; i++) {
            currentSum = System.Math.Max(nums[i], currentSum + nums[i]);
            bestSum = System.Math.Max(bestSum, currentSum);
        }

        return bestSum;
    }
}
