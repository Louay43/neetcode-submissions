// LeetCode 207: Course Schedule.
// Time: O(numCourses + prerequisites.Length).
// Extra space: O(numCourses + prerequisites.Length).
public class Solution {
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        var dependents = new System.Collections.Generic.List<int>[numCourses];
        var inDegree = new int[numCourses];

        for (int course = 0; course < numCourses; course++) {
            dependents[course] = new System.Collections.Generic.List<int>();
        }

        foreach (int[] requirement in prerequisites) {
            int course = requirement[0];
            int prerequisite = requirement[1];
            dependents[prerequisite].Add(course);
            inDegree[course]++;
        }

        var ready = new System.Collections.Generic.Queue<int>();
        for (int course = 0; course < numCourses; course++) {
            if (inDegree[course] == 0) {
                ready.Enqueue(course);
            }
        }

        int completed = 0;
        while (ready.Count > 0) {
            int prerequisite = ready.Dequeue();
            completed++;

            foreach (int course in dependents[prerequisite]) {
                inDegree[course]--;
                if (inDegree[course] == 0) {
                    ready.Enqueue(course);
                }
            }
        }

        return completed == numCourses;
    }
}
