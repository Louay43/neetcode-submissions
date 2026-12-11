// LeetCode 208: Implement Trie (Prefix Tree).
// Each operation takes O(L) time, where L is the word or prefix length.
// Space: O(total characters inserted) in the worst case.
public class Trie {
    private sealed class Node {
        public readonly Node[] Children = new Node[26];
        public bool IsWord;
    }

    private readonly Node root = new Node();

    public Trie() {
    }

    public void Insert(string word) {
        Node node = root;
        foreach (char letter in word) {
            int index = letter - 'a';
            if (node.Children[index] == null) {
                node.Children[index] = new Node();
            }
            node = node.Children[index];
        }
        node.IsWord = true;
    }

    public bool Search(string word) {
        Node node = FindNode(word);
        return node != null && node.IsWord;
    }

    public bool StartsWith(string prefix) {
        return FindNode(prefix) != null;
    }

    private Node FindNode(string text) {
        Node node = root;
        foreach (char letter in text) {
            node = node.Children[letter - 'a'];
            if (node == null) {
                return null;
            }
        }
        return node;
    }
}
