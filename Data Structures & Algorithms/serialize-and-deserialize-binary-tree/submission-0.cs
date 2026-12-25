using System.Collections.Generic;
using System.Text;

public class Codec {
    public string serialize(TreeNode root) {
        if (root == null) {
            return "#";
        }

        var result = new StringBuilder();
        var nodes = new Queue<TreeNode>();
        nodes.Enqueue(root);

        while (nodes.Count > 0) {
            TreeNode node = nodes.Dequeue();
            if (result.Length > 0) {
                result.Append(',');
            }

            if (node == null) {
                result.Append('#');
                continue;
            }

            result.Append(node.val);
            nodes.Enqueue(node.left);
            nodes.Enqueue(node.right);
        }

        return result.ToString();
    }

    public TreeNode deserialize(string data) {
        if (data == "#") {
            return null;
        }

        string[] values = data.Split(',');
        var root = new TreeNode(int.Parse(values[0]));
        var nodes = new Queue<TreeNode>();
        nodes.Enqueue(root);
        int index = 1;

        while (nodes.Count > 0) {
            TreeNode node = nodes.Dequeue();

            if (values[index] != "#") {
                node.left = new TreeNode(int.Parse(values[index]));
                nodes.Enqueue(node.left);
            }
            index++;

            if (values[index] != "#") {
                node.right = new TreeNode(int.Parse(values[index]));
                nodes.Enqueue(node.right);
            }
            index++;
        }

        return root;
    }
}
