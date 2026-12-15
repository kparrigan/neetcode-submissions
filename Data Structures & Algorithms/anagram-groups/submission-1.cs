public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        //TODO: Char frequency based solution
        var groups = new Dictionary<string, List<string>>();

        foreach(var str in strs)
        {
            var sorted = Sort(str);

            if (!groups.ContainsKey(sorted))
            {
                groups.Add(sorted, new List<string>() { str });
            }
            else 
            {
                groups[sorted].Add(str);
            }
        }

        return groups.Values.ToList();
    }

    private string Sort(string s)
    {
        var chars = s.ToCharArray();
        Array.Sort(chars);
        return new string(chars);        
    }
}