// LeetCode 15: 3Sum.
// Time: O(n^2), where n is the length of nums.
// Extra space: O(log n) for sorting, excluding the result.
using System;
using System.Collections.Generic;

public class Solution {
    public IList<IList<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        IList<IList<int>> triples = new List<IList<int>>();

        for (int first = 0; first < nums.Length - 2; first++) {
            if (first > 0 && nums[first] == nums[first - 1]) {
                continue;
            }
            if (nums[first] > 0) {
                break;
            }

            int left = first + 1;
            int right = nums.Length - 1;
            while (left < right) {
                int sum = nums[first] + nums[left] + nums[right];
                if (sum < 0) {
                    left++;
                } else if (sum > 0) {
                    right--;
                } else {
                    triples.Add(new List<int> { nums[first], nums[left], nums[right] });
                    int leftValue = nums[left];
                    int rightValue = nums[right];
                    while (left < right && nums[left] == leftValue) {
                        left++;
                    }
                    while (left < right && nums[right] == rightValue) {
                        right--;
                    }
                }
            }
        }

        return triples;
    }
}

