// LeetCode 230: Kth Smallest Element in a BST.
// Time: O(h + k), where h is the tree height.
// Extra space: O(h) for the traversal stack.
// LeetCode supplies the TreeNode definition.
using System.Collections.Generic;

public class Solution {
    public int KthSmallest(TreeNode root, int k) {
        Stack<TreeNode> stack = new Stack<TreeNode>();
        TreeNode current = root;

        while (current != null || stack.Count > 0) {
            while (current != null) {
                stack.Push(current);
                current = current.left;
            }

            current = stack.Pop();
            k--;
            if (k == 0) {
                return current.val;
            }

            current = current.right;
        }

        throw new System.ArgumentOutOfRangeException(nameof(k));
    }
}
