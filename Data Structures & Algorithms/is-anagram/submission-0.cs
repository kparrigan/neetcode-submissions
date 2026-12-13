public class Solution {
    public bool IsAnagram(string s, string t) {
        var sArray = s.ToCharArray();
        var tArray = t.ToCharArray();        

        if (sArray.Length != tArray.Length)
            return false;

         if (sArray.Length == 0)
            return false;   

        Array.Sort(sArray);
        Array.Sort(tArray);

        for (int i = 0; i < sArray.Length; i++)
        {

            if (sArray[i] != tArray[i])
                return false;
        }

        return true;
    }
}
