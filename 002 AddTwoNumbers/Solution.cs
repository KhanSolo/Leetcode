//Definition for singly-linked list.
using System.Diagnostics;

public class ListNode {
      public int val;
      public ListNode? next;
      public ListNode(int val=0, ListNode? next=null) {
          this.val = val;
          this.next = next;
      }
  }
 
public class Solution {
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        int carry = 0;
        ListNode head = new(0);
        ListNode tail = head;
        // l1 = [8], l2 = [3]
        while(l1!=null || l2!=null || carry ==1) {
            var prev = tail;
            int sum = carry;

            if(l1!=null){
                sum += l1.val;
                l1 = l1.next;
            } 

            if(l2!=null)
            {
                sum += l2.val;
                l2 = l2.next;
            }

            carry = sum / 10;
            tail = new(sum % 10);
            prev.next = tail;
        }

        return head.next;
    }

    static void Main()
    {
        var sol = new Solution();
        sol.Assert([2,4,3], [5,6,4], [7,0,8]);
        sol.Assert([0], [0], [0]);
        sol.Assert([9,9,9,9,9,9,9], [9,9,9,9], [8,9,9,9,0,0,0,1]);
        Console.WriteLine("Tests passed!");
    }

    private void Assert(int[] arr1, int[] arr2, int[] expected)
    {
        var l1 = ToList(arr1);
        var l2 = ToList(arr2);
        var actual = AddTwoNumbers(l1!, l2!);
        var actualArr = ToArray(actual);
        AssertArrays(actualArr, expected);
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

    private int[] ToArray(ListNode? head)
    {
        var list = new List<int>();
        while(head != null)
        {
            list.Add(head.val);
            head = head.next;
        }
        return [.. list];
    }

    private void AssertArrays(int[] actual, int[] expected)
    {
        Debug.Assert(actual.Length == expected.Length);
        for(int i=0; i<actual.Length; i++)
        {
            Debug.Assert(actual[i]==expected[i]);
        }
    }
}