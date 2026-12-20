// LeetCode 416: Partition Equal Subset Sum.
// Time: O(n * target). Extra space: O(target).
public class Solution {
    public bool CanPartition(int[] nums) {
        int sum = 0;
        foreach (int number in nums) {
            sum += number;
        }

        if ((sum & 1) != 0) {
            return false;
        }

        int target = sum / 2;
        bool[] reachable = new bool[target + 1];
        reachable[0] = true;

        foreach (int number in nums) {
            for (int value = target; value >= number; value--) {
                reachable[value] |= reachable[value - number];
            }

            if (reachable[target]) {
                return true;
            }
        }

        return reachable[target];
    }
}
