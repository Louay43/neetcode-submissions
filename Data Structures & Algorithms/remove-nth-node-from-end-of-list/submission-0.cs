// LeetCode 19: Remove Nth Node From End of List.
// Time: O(n), where n is the number of nodes.
// Extra space: O(1). The existing nodes are reused.
// LeetCode supplies the ListNode definition.
public class Solution {
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        ListNode dummy = new ListNode(0, head);
        ListNode fast = dummy;
        ListNode slow = dummy;

        for (int i = 0; i < n; i++) {
            fast = fast.next;
        }

        while (fast.next != null) {
            fast = fast.next;
            slow = slow.next;
        }

        slow.next = slow.next.next;
        return dummy.next;
    }
}
