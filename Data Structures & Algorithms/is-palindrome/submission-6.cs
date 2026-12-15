public class Solution {
    public bool IsPalindrome(string s) {
        var len = s.Length;
        int i = 0, j = len - 1;

        while(j > i)
        {
            //skip non-alpha numeric
            if (!char.IsLetterOrDigit(s[i]))
            {
                i++;
                continue;
            }

            if (!char.IsLetterOrDigit(s[j]))
            {
                j--;
                continue;
            }           

            if (char.ToLowerInvariant(s[i]) != char.ToLowerInvariant(s[j]))
            {            
                return false;
            }
            
            i++;
            j--;
        }

        return true;
    }
}
