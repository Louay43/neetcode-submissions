// LeetCode 213: House Robber II.
// Time: O(n). Extra space: O(1).
public class Solution {
    public int Rob(int[] nums) {
        if (nums.Length == 1) {
            return nums[0];
        }

        return System.Math.Max(
            RobRange(nums, 0, nums.Length - 2),
            RobRange(nums, 1, nums.Length - 1));
    }

    private static int RobRange(int[] nums, int start, int end) {
        int twoHousesBack = 0;
        int previousHouse = 0;

        for (int i = start; i <= end; i++) {
            int best = System.Math.Max(previousHouse, twoHousesBack + nums[i]);
            twoHousesBack = previousHouse;
            previousHouse = best;
        }

        return previousHouse;
    }
}
