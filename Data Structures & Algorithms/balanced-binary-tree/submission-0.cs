// LeetCode 110: Balanced Binary Tree.
// Time: O(n), where n is the number of nodes.
// Extra space: O(h) for the recursion stack, where h is the tree height.
// LeetCode supplies the TreeNode definition.
public class Solution {
    public bool IsBalanced(TreeNode root) {
        return HeightOrUnbalanced(root) != -1;
    }

    private int HeightOrUnbalanced(TreeNode node) {
        if (node == null) {
            return 0;
        }

        int leftHeight = HeightOrUnbalanced(node.left);
        if (leftHeight == -1) {
            return -1;
        }

        int rightHeight = HeightOrUnbalanced(node.right);
        if (rightHeight == -1 || System.Math.Abs(leftHeight - rightHeight) > 1) {
            return -1;
        }

        return 1 + System.Math.Max(leftHeight, rightHeight);
    }
}
