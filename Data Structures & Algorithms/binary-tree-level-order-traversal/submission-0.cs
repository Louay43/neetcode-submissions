// LeetCode 102: Binary Tree Level Order Traversal.
// Time: O(n), where n is the number of nodes.
// Extra space: O(n) for the result and the queue.
// LeetCode supplies the TreeNode definition.
public class Solution {
    public System.Collections.Generic.IList<System.Collections.Generic.IList<int>> LevelOrder(TreeNode root) {
        var levels = new System.Collections.Generic.List<System.Collections.Generic.IList<int>>();
        if (root == null) {
            return levels;
        }

        var queue = new System.Collections.Generic.Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0) {
            int levelSize = queue.Count;
            var level = new System.Collections.Generic.List<int>(levelSize);

            for (int i = 0; i < levelSize; i++) {
                TreeNode node = queue.Dequeue();
                level.Add(node.val);

                if (node.left != null) {
                    queue.Enqueue(node.left);
                }
                if (node.right != null) {
                    queue.Enqueue(node.right);
                }
            }

            levels.Add(level);
        }

        return levels;
    }
}
