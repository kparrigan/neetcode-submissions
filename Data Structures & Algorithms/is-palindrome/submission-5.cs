public class Solution {
    public bool IsPalindrome(string s) {
        //TODO solve without regex
        //var sanitized = Regex.Replace(s, @"[^a-zA-Z0-9]", "")
                     //.ToLowerInvariant();

        var chars = s.ToLowerInvariant().ToCharArray();
        var len = chars.Length;
        int i = 0, j = len - 1;

        while(j > i)
        {
            Console.WriteLine($"i: {i}:{chars[i]}");
            Console.WriteLine($"j: {j}:{chars[j]}");

            //skip non-alpha numeric
            if (!char.IsLetterOrDigit(chars[i]))
            {
                i++;
                continue;
            }

            if (!char.IsLetterOrDigit(chars[j]))
            {
                j--;
                continue;
            }           

            if (chars[i] != chars[j])
            {            
                return false;
            }
            
            i++;
            j--;
        }

        /*for(int i = 0, j = len - 1; j > i; i++, j--)
        {

            if (chars[i] != chars[j])
            {
                Console.WriteLine($"i: {i}");
                Console.WriteLine($"j: {j}");
                return false;
            }
        }*/

        return true;
    }
}
