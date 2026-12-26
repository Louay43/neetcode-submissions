public class Solution {
    public string LongestPalindrome(string s) {
        int bestStart = 0;
        int bestLength = 0;

        for (int center = 0; center < s.Length; center++) {
            Expand(s, center, center, ref bestStart, ref bestLength);
            Expand(s, center, center + 1, ref bestStart, ref bestLength);
        }

        return s.Substring(bestStart, bestLength);
    }

    private static void Expand(string s, int left, int right, ref int bestStart, ref int bestLength) {
        while (left >= 0 && right < s.Length && s[left] == s[right]) {
            left--;
            right++;
        }

        int length = right - left - 1;
        if (length > bestLength) {
            bestStart = left + 1;
            bestLength = length;
        }
    }
}
