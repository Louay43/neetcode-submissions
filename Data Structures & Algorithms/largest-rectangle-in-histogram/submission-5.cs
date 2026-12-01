public class Solution {
    public int LargestRectangleArea(int[] heights) {
        return Solve(heights, 0, heights.Length - 1);
    }

    private int Solve(int[] heights, int left, int right) {
        if (left == right)
            return heights[left];

        int mid = left + (right - left) / 2;

        int maxArea = Math.Max(
            Solve(heights, left, mid),
            Solve(heights, mid + 1, right)
        );

        int l = mid;
        int r = mid + 1;

        int minHeight = Math.Min(heights[l], heights[r]);
        maxArea = Math.Max(maxArea, minHeight * 2);

        while (l > left || r < right) {
            if (r < right && 
                (l == left || heights[r + 1] > heights[l - 1])) {
                r++;
                minHeight = Math.Min(minHeight, heights[r]);
            }
            else {
                l--;
                minHeight = Math.Min(minHeight, heights[l]);
            }

            maxArea = Math.Max(maxArea, minHeight * (r - l + 1));
        }

        return maxArea;
    }
}