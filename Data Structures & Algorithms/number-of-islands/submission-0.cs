// AI-generated solution for LeetCode 200: Number of Islands.
// Time: O(m * n), where m and n are the grid dimensions.
// Extra space: O(m * n) in the worst case for the traversal stack.
using System.Collections.Generic;

public class Solution {
    public int NumIslands(char[][] grid) {
        int rows = grid.Length;
        int columns = grid[0].Length;
        int islands = 0;
        var stack = new Stack<int>();

        for (int row = 0; row < rows; row++) {
            for (int column = 0; column < columns; column++) {
                if (grid[row][column] != '1') {
                    continue;
                }

                islands++;
                grid[row][column] = '0';
                stack.Push(row * columns + column);

                while (stack.Count > 0) {
                    int cell = stack.Pop();
                    int currentRow = cell / columns;
                    int currentColumn = cell % columns;

                    if (currentRow > 0 && grid[currentRow - 1][currentColumn] == '1') {
                        grid[currentRow - 1][currentColumn] = '0';
                        stack.Push((currentRow - 1) * columns + currentColumn);
                    }
                    if (currentRow + 1 < rows && grid[currentRow + 1][currentColumn] == '1') {
                        grid[currentRow + 1][currentColumn] = '0';
                        stack.Push((currentRow + 1) * columns + currentColumn);
                    }
                    if (currentColumn > 0 && grid[currentRow][currentColumn - 1] == '1') {
                        grid[currentRow][currentColumn - 1] = '0';
                        stack.Push(currentRow * columns + currentColumn - 1);
                    }
                    if (currentColumn + 1 < columns && grid[currentRow][currentColumn + 1] == '1') {
                        grid[currentRow][currentColumn + 1] = '0';
                        stack.Push(currentRow * columns + currentColumn + 1);
                    }
                }
            }
        }

        return islands;
    }
}

