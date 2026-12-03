using System.Diagnostics;

public class Solution {
    public int MinSubArrayLen(int target, int[] nums) { 
        int sum = 0, size = int.MaxValue;
        int l = 0,  r= 0;
        while (r < nums.Length)
        {            
            sum += nums[r];
            while(sum >= target)
            {
                var curSize = r-l+1;
                size = Math.Min(size, curSize);
                sum -= nums[l];
                l++;
            }
            r++;
        }
        return size==int.MaxValue //not changed
                    ? 0
                    : size;
    }

    static void Main()
    {
        var sol = new Solution();
        sol.Assert(7, [2,3,1,2,4,3], 2);
        sol.Assert(4, [1,4,4], 1);
        sol.Assert(11, [1,1,1,1,1,1,1,1], 0);
        Console.WriteLine("Tests passed!");
    }

    private void Assert(int target, int[] nums, int expected)
    {
        var actual = MinSubArrayLen(target, nums);
        Debug.Assert(actual == expected, $"actual: {actual}, expected: {expected}");
    }
}