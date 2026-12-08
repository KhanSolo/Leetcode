using System.Diagnostics;

public class Solution {

    public int NumJewelsInStones(string jewels, string stones) {
        HashSet<char> set = [.. jewels];
        int count=0;
        foreach(var ch in stones)
        {
            if(set.Contains(ch)) count++;
        }
        return count;
    }

    static void Main() {
        var sol = new Solution();
        sol.Assert("aA", "aAAbbbb", 3);
        sol.Assert("z", "ZZ", 0);
        Console.WriteLine("Tests passed!");
    }

    void Assert(string jewels, string stones, int expected)
    {
        var actual = NumJewelsInStones(jewels, stones);
        Debug.Assert(actual == expected);
    }
}