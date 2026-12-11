// LeetCode 11: Container With Most Water.
// Time: O(n), where n is the number of heights.
// Extra space: O(1).
public class Solution {
    public int MaxArea(int[] height) {
        int left = 0;
        int right = height.Length - 1;
        int bestArea = 0;

        while (left < right) {
            int shorterHeight = System.Math.Min(height[left], height[right]);
            int area = shorterHeight * (right - left);
            bestArea = System.Math.Max(bestArea, area);

            if (height[left] <= height[right]) {
                left++;
            } else {
                right--;
            }
        }

        return bestArea;
    }
}
