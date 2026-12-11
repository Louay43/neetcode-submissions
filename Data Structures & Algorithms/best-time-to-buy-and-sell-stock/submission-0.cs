// AI-generated solution for LeetCode 121: Best Time to Buy and Sell Stock.
// Time: O(n), where n is the number of prices.
// Extra space: O(1).
public class Solution {
    public int MaxProfit(int[] prices) {
        int lowestPrice = int.MaxValue;
        int bestProfit = 0;

        foreach (int price in prices) {
            if (price < lowestPrice) {
                lowestPrice = price;
            } else {
                int profit = price - lowestPrice;
                if (profit > bestProfit) {
                    bestProfit = profit;
                }
            }
        }

        return bestProfit;
    }
}
