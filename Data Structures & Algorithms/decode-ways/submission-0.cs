// LeetCode 91: Decode Ways.
// Time: O(n), where n is the number of digits.
// Extra space: O(1).
public class Solution {
    public int NumDecodings(string s) {
        if (s.Length == 0 || s[0] == '0') {
            return 0;
        }

        int twoBack = 1;
        int oneBack = 1;

        for (int i = 1; i < s.Length; i++) {
            int ways = 0;

            if (s[i] != '0') {
                ways += oneBack;
            }

            if (s[i - 1] == '1' ||
                (s[i - 1] == '2' && s[i] <= '6')) {
                ways += twoBack;
            }

            twoBack = oneBack;
            oneBack = ways;
        }

        return oneBack;
    }
}

