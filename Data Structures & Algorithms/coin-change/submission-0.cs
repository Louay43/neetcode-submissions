// AI-generated solution for LeetCode 322: Coin Change.
// Time: O(amount * coins.Length).
// Extra space: O(amount).
public class Solution {
    public int CoinChange(int[] coins, int amount) {
        int[] minimumCoins = new int[amount + 1];
        int unreachable = amount + 1;

        for (int value = 1; value <= amount; value++) {
            minimumCoins[value] = unreachable;

            foreach (int coin in coins) {
                if (coin <= value && minimumCoins[value - coin] != unreachable) {
                    int candidate = minimumCoins[value - coin] + 1;
                    if (candidate < minimumCoins[value]) {
                        minimumCoins[value] = candidate;
                    }
                }
            }
        }

        return minimumCoins[amount] == unreachable ? -1 : minimumCoins[amount];
    }
}
