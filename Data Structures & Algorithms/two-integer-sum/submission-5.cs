public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        if (nums.Length < 2)
            return [];

        var dict = new Dictionary<int, int>();

        for(int i = 0; i < nums.Length; i++)
        {
            var num = nums[i];
            if (!dict.ContainsKey(num))
            {
                dict.Add(num, i);
            }
        }

        for(int i = 0; i < nums.Length; i++)
        {
            var num = nums[i];
            var diff = target - num;

            if (dict.ContainsKey(diff) && i != dict[diff])
            {
                return new int[2] {Math.Min(i, dict[diff]), Math.Max(i, dict[diff])};
            }
        }

        return [];
    }
}