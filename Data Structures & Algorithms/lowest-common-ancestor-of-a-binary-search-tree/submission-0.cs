public class Solution {
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        int lower = System.Math.Min(p.val, q.val);
        int upper = System.Math.Max(p.val, q.val);

        TreeNode node = root;
        while (node != null) {
            if (node.val > upper) {
                node = node.left;
            } else if (node.val < lower) {
                node = node.right;
            } else {
                return node;
            }
        }

        return null;
    }
}
