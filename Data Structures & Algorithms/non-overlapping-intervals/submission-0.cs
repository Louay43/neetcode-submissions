using System;

public class Solution
{
    public int EraseOverlapIntervals(int[][] intervals)
    {
        Array.Sort(intervals, (first, second) => first[1].CompareTo(second[1]));

        int removed = 0;
        int lastEnd = int.MinValue;

        foreach (int[] interval in intervals)
        {
            if (interval[0] < lastEnd)
            {
                removed++;
            }
            else
            {
                lastEnd = interval[1];
            }
        }

        return removed;
    }
}
