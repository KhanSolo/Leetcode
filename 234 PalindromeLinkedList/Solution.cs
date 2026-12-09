//  Definition for singly-linked list.
using System.Diagnostics;

public class ListNode {
    public int val;
    public ListNode next;
    public ListNode(int val=0, ListNode next=null) {
        this.val = val;
        this.next = next;
    }
}

public class Solution {
    public bool IsPalindrome(ListNode? head) {

        if(head is null) return true;
        var lnode=head; var rnode=head;
        var stack = new Stack<int>();

        while(lnode != null)
        {
            var next = rnode.next is not null;
            var nextnext = next && rnode.next.next is not null;
            if(next && nextnext)
            {
                rnode = rnode.next.next;
            }

            if(!next && !nextnext)
            {
                lnode = lnode.next;
                break;
            }
            else
            if(next && !nextnext)
            {
                stack.Push(lnode.val);
                lnode = lnode.next;
                break;
            }
            else
            {
                stack.Push(lnode.val);
                lnode = lnode.next;
            }
        }

        while(lnode != null)
        {
            var val = stack.Pop();
            if(val != lnode.val) return false;
            lnode = lnode.next;
        }

        return true;
    }

    static void Main()
    {
        var sol = new Solution();
        sol.Assert([1,2,2,1,5], false);
        sol.Assert([1,2,3,4], false);
        sol.Assert([1,2,3,1], false);
        sol.Assert([1,2], false);
        sol.Assert([1,1], true);
        sol.Assert([1,2,2,1], true);
        sol.Assert([1,2,3,2,1], true);
        sol.Assert([1,2,3,4,1], false);
        sol.Assert([1,2,3,4,5], false);
        sol.Assert([1,2,3,3,2,1], true);
        Console.WriteLine("Tests passed!");
    }

    void Assert(int[] arr, bool expected)
    {
        var head = ToList(arr);
        var actual = IsPalindrome(head);
        Debug.Assert(actual == expected);        
    }

    private ListNode? ToList(int[] arr)
    {
        var head = new ListNode(0); // dummy
        var tail = head;
        foreach(var val in arr)
        {
            var prev = tail;
            tail = new(val);
            prev.next = tail;
        }
        return head.next;
    }
}
