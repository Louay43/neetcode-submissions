using System;

public class Solution
{
    public int MinMeetingRooms(int[][] intervals)
    {
        int count = intervals.Length;
        int[] starts = new int[count];
        int[] ends = new int[count];

        for (int i = 0; i < count; i++)
        {
            starts[i] = intervals[i][0];
            ends[i] = intervals[i][1];
        }

        Array.Sort(starts);
        Array.Sort(ends);

        int endIndex = 0;
        int rooms = 0;

        for (int i = 0; i < count; i++)
        {
            while (endIndex < i && ends[endIndex] <= starts[i])
            {
                endIndex++;
            }

            rooms = Math.Max(rooms, i - endIndex + 1);
        }

        return rooms;
    }
}
