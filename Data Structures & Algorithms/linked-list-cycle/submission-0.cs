// AI-generated solution for LeetCode 141: Linked List Cycle.
// Time: O(n), where n is the number of reachable nodes.
// Extra space: O(1).
// LeetCode supplies the ListNode definition.
public class Solution {
    public bool HasCycle(ListNode head) {
        ListNode slow = head;
        ListNode fast = head;

        while (fast != null && fast.next != null) {
            slow = slow.next;
            fast = fast.next.next;

            if (slow == fast) {
                return true;
            }
        }

        return false;
    }
}
