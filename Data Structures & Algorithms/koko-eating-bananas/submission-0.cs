using System;

public class Solution
{
    public int MinEatingSpeed(int[] piles, int h)
    {
        int left = 1;
        int right = 0;

        foreach (int pile in piles)
        {
            right = Math.Max(right, pile);
        }

        while (left < right)
        {
            int speed = left + (right - left) / 2;
            long hours = 0;

            foreach (int pile in piles)
            {
                hours += (pile - 1L) / speed + 1;
            }

            if (hours <= h)
            {
                right = speed;
            }
            else
            {
                left = speed + 1;
            }
        }

        return left;
    }
}

