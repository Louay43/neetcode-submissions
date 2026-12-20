// AI-generated solution for LeetCode 78: Subsets.
// Time: O(n * 2^n).
// Extra space: O(n), excluding the output.
using System.Collections.Generic;

public class Solution {
    public IList<IList<int>> Subsets(int[] nums) {
        IList<IList<int>> result = new List<IList<int>>();
        List<int> current = new List<int>();

        void Generate(int index) {
            if (index == nums.Length) {
                result.Add(new List<int>(current));
                return;
            }

            Generate(index + 1);

            current.Add(nums[index]);
            Generate(index + 1);
            current.RemoveAt(current.Count - 1);
        }

        Generate(0);
        return result;
    }
}
