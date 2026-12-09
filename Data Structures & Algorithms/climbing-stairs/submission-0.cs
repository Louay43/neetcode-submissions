// AI-generated solution for LeetCode 70: Climbing Stairs.
// Time: O(n), where n is the number of stairs.
// Extra space: O(1).
public class Solution {
    public int ClimbStairs(int n) {
        int oneStepBehind = 1;
        int twoStepsBehind = 1;

        for (int step = 2; step <= n; step++) {
            int ways = oneStepBehind + twoStepsBehind;
            twoStepsBehind = oneStepBehind;
            oneStepBehind = ways;
        }

        return oneStepBehind;
    }
}
