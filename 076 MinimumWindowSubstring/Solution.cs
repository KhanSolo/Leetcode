using System.Diagnostics;

// 1 Use two pointers to create a window of letters in s, which would have all the characters from t.
// 2 Expand the right pointer until all the characters of t are covered.
// 3 Once all the characters are covered, move the left pointer and ensure that all the characters
//   are still covered to minimize the subarray size.
// 4 Continue expanding the right and left pointers until you reach the end of s.

public class Solution {
    public string MinWindow(string s, string t) {
        if(s.Length is 0) return string.Empty;
        if(t.Length is 0) return string.Empty;
        if(t.Length > s.Length) return string.Empty;

        var tMap = new Dictionary<char, int>();
        for(int i=0; i<t.Length; i++)
            tMap[t[i]] = tMap.GetValueOrDefault(t[i]) + 1;
        
        int required = tMap.Count; // unique chars, it'll be 3 for "AABC"
        int formed = 0; //  How many of these unique characters have already reached the required
        //  (or a greater) number of occurrences within the current window s[l..r]
        //  When formed == required, the window contains all characters from t,
        //  accounting for their respective multiplicities

        int l=0, r=0;
        var sMap = new Dictionary<char, int>();

        int minLen = int.MaxValue;
        int bestStart = 0;

        while (r < s.Length)
        {
            // Add s[r] to the window
            char rightChar = s[r];
            sMap[rightChar] = sMap.GetValueOrDefault(rightChar) + 1;
            
            if( //checks whether the character rightChar is needed at all for the string t
                // If it is, it retrieves the required quantity
                tMap.TryGetValue(rightChar, out var rightCount) 
                    &&
                // checks whether the count of this character in the window has reached exactly the required value
                sMap[rightChar] == rightCount)
            {
                // records that the requirement for rightChar is fully met
                formed++;
            }

            while(l<=r && formed == required)
            {
                var currentLen = r - l + 1;
                if(currentLen < minLen)
                {
                    minLen = currentLen;
                    bestStart = l;
                }

                char leftChar = s[l];
                sMap[leftChar]--;

                if(//checks whether the character leftChar being removed from the window
                    // is one of the characters being searched for in t
                    tMap.TryGetValue(leftChar, out var leftCount)
                     &&
                    // checks whether the number of these symbols in the window
                    //  has fallen below the required amount.
                    sMap[leftChar] < leftCount)
                {
                    // Example: Suppose we need two 'A's (leftCount == 2), but there are three in the current window.
                    // When the first 'A' is removed, two remain in the window (2 < 2 is false);
                    // the window remains valid, and the value of `formed` does not change.
                    // However, when the next 'A' is removed, only one remains (1 < 2 is true), and `formed` decreases by one.
                    formed--;
                }

                l++;
            }

            //Move r
            r++;
        }

        return minLen == int.MaxValue ? "" : s.Substring(bestStart, minLen);
    }

    static void Main()
    {
        var sol = new Solution();
        sol.Assert("ADOBECODEBANC", "ABC", "BANC");
        sol.Assert("a", "a", "a");
        sol.Assert("a", "aa", "");
        Console.WriteLine("Tests passed!");
    }

    private void Assert(string s, string t, string expected)
    {
        var actual = MinWindow(s,t);
        Debug.Assert(actual == expected, $"actual: {actual}, expected: {expected}");
    }
}
