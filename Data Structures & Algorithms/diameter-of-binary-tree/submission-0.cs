// LeetCode 543: Diameter of Binary Tree.
// Time: O(n), where n is the number of nodes.
// Extra space: O(n).
public class Solution {
    public int DiameterOfBinaryTree(TreeNode root) {
        if (root == null) return 0;

        var stack = new System.Collections.Generic.Stack<(TreeNode node, bool visited)>();
        var heights = new System.Collections.Generic.Dictionary<TreeNode, int>();
        int diameter = 0;
        stack.Push((root, false));

        while (stack.Count > 0) {
            var (node, visited) = stack.Pop();
            if (!visited) {
                stack.Push((node, true));
                if (node.right != null) stack.Push((node.right, false));
                if (node.left != null) stack.Push((node.left, false));
                continue;
            }

            int leftHeight = node.left == null ? 0 : heights[node.left];
            int rightHeight = node.right == null ? 0 : heights[node.right];
            diameter = System.Math.Max(diameter, leftHeight + rightHeight);
            heights[node] = 1 + System.Math.Max(leftHeight, rightHeight);
        }

        return diameter;
    }
}

