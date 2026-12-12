// LeetCode 199: Binary Tree Right Side View.
// Time: O(n), where n is the number of nodes.
// Extra space: O(w), where w is the maximum width of the tree.
// LeetCode supplies the TreeNode definition.
using System.Collections.Generic;

public class Solution {
    public IList<int> RightSideView(TreeNode root) {
        List<int> view = new List<int>();
        if (root == null) {
            return view;
        }

        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0) {
            int levelSize = queue.Count;
            for (int i = 0; i < levelSize; i++) {
                TreeNode node = queue.Dequeue();
                if (i == levelSize - 1) {
                    view.Add(node.val);
                }

                if (node.left != null) {
                    queue.Enqueue(node.left);
                }
                if (node.right != null) {
                    queue.Enqueue(node.right);
                }
            }
        }

        return view;
    }
}
