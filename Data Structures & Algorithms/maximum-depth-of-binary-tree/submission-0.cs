// LeetCode 104: Maximum Depth of Binary Tree.
// Time: O(n), where n is the number of nodes.
// Extra space: O(w), where w is the maximum width of the tree.
// LeetCode supplies the TreeNode definition.
using System.Collections.Generic;

public class Solution {
    public int MaxDepth(TreeNode root) {
        if (root == null) {
            return 0;
        }

        Queue<TreeNode> nodes = new Queue<TreeNode>();
        nodes.Enqueue(root);
        int depth = 0;

        while (nodes.Count > 0) {
            int levelSize = nodes.Count;
            for (int i = 0; i < levelSize; i++) {
                TreeNode node = nodes.Dequeue();
                if (node.left != null) {
                    nodes.Enqueue(node.left);
                }
                if (node.right != null) {
                    nodes.Enqueue(node.right);
                }
            }
            depth++;
        }

        return depth;
    }
}

