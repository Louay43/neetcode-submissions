// LeetCode 45: Jump Game II.
// Time: O(n). Extra space: O(1).
public class Solution {
    public int Jump(int[] nums) {
        int jumps = 0;
        int currentEnd = 0;
        int farthest = 0;

        for (int i = 0; i < nums.Length - 1; i++) {
            int reach = i + nums[i];
            if (reach > farthest) {
                farthest = reach;
            }

            if (i == currentEnd) {
                jumps++;
                currentEnd = farthest;
                if (currentEnd >= nums.Length - 1) {
                    break;
                }
            }
        }

        return jumps;
    }
}
