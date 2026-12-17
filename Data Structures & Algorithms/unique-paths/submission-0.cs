// LeetCode 62: Unique Paths.
// Time: O(m * n). Extra space: O(n).
public class Solution {
    public int UniquePaths(int m, int n) {
        int[] paths = new int[n];
        for (int column = 0; column < n; column++) {
            paths[column] = 1;
        }

        for (int row = 1; row < m; row++) {
            for (int column = 1; column < n; column++) {
                paths[column] += paths[column - 1];
            }
        }

        return paths[n - 1];
    }
}

