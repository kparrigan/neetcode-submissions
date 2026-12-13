public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        if (nums.Length < 2)
            return [];

        for(int i = 0; i < nums.Length - 1; i++)
            for(int j = 0; j < nums.Length; j++)
            {
                if (nums[i] == nums[j])
                    continue;

                if (nums[i] + nums[j] == target)
                {
                    return new int[2] {i, j};
                }   
            }

        return [];
    }
}