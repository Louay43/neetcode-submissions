public class Solution {
    public int LargestRectangleArea(int[] heights) {
        int n = heights.Length;

        int[] parent = new int[n];
        int[] size = new int[n];
        int[] order = new int[n];
        bool[] active = new bool[n];

        for (int i = 0; i < n; i++) {
            parent[i] = i;
            size[i] = 1;
            order[i] = i;
        }

        Array.Sort(order, (a, b) => heights[b].CompareTo(heights[a]));

        int Find(int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }

            return x;
        }

        void Union(int a, int b) {
            a = Find(a);
            b = Find(b);

            if (a == b)
                return;

            if (size[a] < size[b])
                (a, b) = (b, a);

            parent[b] = a;
            size[a] += size[b];
        }

        int maxArea = 0;

        foreach (int i in order) {
            active[i] = true;

            if (i > 0 && active[i - 1])
                Union(i, i - 1);

            if (i < n - 1 && active[i + 1])
                Union(i, i + 1);

            maxArea = Math.Max(maxArea, heights[i] * size[Find(i)]);
        }

        return maxArea;
    }
}