// AI-generated solution for LeetCode 153: Find Minimum in Rotated Sorted Array.
// Time: O(log n), where n is the number of elements.
// Extra space: O(1).
public class Solution {
    public int FindMin(int[] nums) {
        int left = 0;
        int right = nums.Length - 1;

        while (left < right) {
            int mid = left + (right - left) / 2;

            if (nums[mid] > nums[right]) {
                left = mid + 1;
            } else {
                right = mid;
            }
        }

        return nums[left];
    }
}

