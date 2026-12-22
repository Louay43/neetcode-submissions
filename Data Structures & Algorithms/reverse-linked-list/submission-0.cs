// LeetCode 206: Reverse Linked List.
// Time: O(n), where n is the number of nodes.
// Extra space: O(1). The existing nodes are reused.
// LeetCode supplies the ListNode definition.
public class Solution {
    public ListNode ReverseList(ListNode head) {
        ListNode previous = null;
        ListNode current = head;

        while (current != null) {
            ListNode next = current.next;
            current.next = previous;
            previous = current;
            current = next;
        }

        return previous;
    }
}
