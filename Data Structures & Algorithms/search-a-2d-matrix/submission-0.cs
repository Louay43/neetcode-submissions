// AI-generated solution for LeetCode 74: Search a 2D Matrix.
// Time: O(log(m * n)), where m is the number of rows and n is the number of columns.
// Extra space: O(1).
public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        if (matrix.Length == 0 || matrix[0].Length == 0) {
            return false;
        }

        int columns = matrix[0].Length;
        int left = 0;
        int right = matrix.Length * columns - 1;

        while (left <= right) {
            int mid = left + (right - left) / 2;
            int value = matrix[mid / columns][mid % columns];

            if (value == target) {
                return true;
            }

            if (value < target) {
                left = mid + 1;
            } else {
                right = mid - 1;
            }
        }

        return false;
    }
}
