public class Solution {
    public int LargestRectangleArea(int[] heights) {
        int n = heights.Length;
        int[] left = new int[n];
        int[] right = new int[n];

        for (int i = 0; i < n; i++) {
            int j = i - 1;

            while (j >= 0 && heights[j] >= heights[i]) {
                j = left[j];
            }

            left[i] = j;
        }

        for (int i = n - 1; i >= 0; i--) {
            int j = i + 1;

            while (j < n && heights[j] >= heights[i]) {
                j = right[j];
            }

            right[i] = j;
        }

        int maxArea = 0;

        for (int i = 0; i < n; i++) {
            int width = right[i] - left[i] - 1;
            maxArea = Math.Max(maxArea, heights[i] * width);
        }

        return maxArea;
    }
}