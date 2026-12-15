public class Solution {
    public bool IsPalindrome(string s) {
        //TODO solve without regex
        var sanitized = Regex.Replace(s, @"[^a-zA-Z0-9]", "")
                     .ToLowerInvariant();

        var chars = sanitized.ToCharArray();
        var len = chars.Length;

        for(int i = 0, j = len - 1; j > i; i++, j--)
        {
            if (chars[i] != chars[j])
            {
                Console.WriteLine($"i: {i}");
                Console.WriteLine($"j: {j}");
                return false;
            }
        }

        return true;
    }
}
