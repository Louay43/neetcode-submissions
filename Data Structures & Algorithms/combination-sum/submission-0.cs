// LeetCode 39: Combination Sum.
// Time: O(N^(T/M)), where N is the number of candidates, T is the target,
// and M is the smallest candidate; output copying adds O(T/M) per combination.
// Extra space: O(T/M) for the current combination and recursion stack,
// excluding the output.
public class Solution {
    public System.Collections.Generic.IList<System.Collections.Generic.IList<int>> CombinationSum(int[] candidates, int target) {
        System.Array.Sort(candidates);
        var result = new System.Collections.Generic.List<System.Collections.Generic.IList<int>>();
        var combination = new System.Collections.Generic.List<int>();
        Search(0, target, candidates, combination, result);
        return result;
    }

    private void Search(
        int start,
        int remaining,
        int[] candidates,
        System.Collections.Generic.List<int> combination,
        System.Collections.Generic.List<System.Collections.Generic.IList<int>> result) {
        if (remaining == 0) {
            result.Add(new System.Collections.Generic.List<int>(combination));
            return;
        }

        for (int i = start; i < candidates.Length; i++) {
            if (candidates[i] > remaining) {
                break;
            }

            combination.Add(candidates[i]);
            Search(i, remaining - candidates[i], candidates, combination, result);
            combination.RemoveAt(combination.Count - 1);
        }
    }
}

