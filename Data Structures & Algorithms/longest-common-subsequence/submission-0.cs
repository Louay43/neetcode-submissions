// LeetCode 1143: Longest Common Subsequence.
// Time: O(m * n). Extra space: O(min(m, n)).
public class Solution {
    public int LongestCommonSubsequence(string text1, string text2) {
        if (text1.Length < text2.Length) {
            string temp = text1;
            text1 = text2;
            text2 = temp;
        }

        int[] lengths = new int[text2.Length + 1];
        for (int i = 1; i <= text1.Length; i++) {
            int diagonal = 0;
            for (int j = 1; j <= text2.Length; j++) {
                int above = lengths[j];
                if (text1[i - 1] == text2[j - 1]) {
                    lengths[j] = diagonal + 1;
                } else {
                    lengths[j] = System.Math.Max(lengths[j], lengths[j - 1]);
                }
                diagonal = above;
            }
        }

        return lengths[text2.Length];
    }
}
