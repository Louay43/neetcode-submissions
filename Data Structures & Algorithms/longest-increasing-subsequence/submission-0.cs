// LeetCode 300: Longest Increasing Subsequence.
// Time: O(n log n), where n is the length of nums.
// Extra space: O(n).
using System.Collections.Generic;

public class Solution {
    public int LengthOfLIS(int[] nums) {
        List<int> tails = new List<int>();

        foreach (int value in nums) {
            int left = 0;
            int right = tails.Count;

            while (left < right) {
                int middle = left + (right - left) / 2;
                if (tails[middle] < value) {
                    left = middle + 1;
                } else {
                    right = middle;
                }
            }

            if (left == tails.Count) {
                tails.Add(value);
            } else {
                tails[left] = value;
            }
        }

        return tails.Count;
    }
}

