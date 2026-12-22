// LeetCode 198: House Robber.
// Time: O(n).
// Extra space: O(1).
public class Solution {
    public int Rob(int[] nums) {
        int twoHousesBack = 0;
        int previousHouse = 0;

        foreach (int money in nums) {
            int best = System.Math.Max(previousHouse, twoHousesBack + money);
            twoHousesBack = previousHouse;
            previousHouse = best;
        }

        return previousHouse;
    }
}
