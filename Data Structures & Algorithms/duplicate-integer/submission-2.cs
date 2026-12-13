public class Solution {
    public bool hasDuplicate(int[] nums) {
            if (nums.Length == 0 || nums.Length == 1)
                return false;
            
            Array.Sort(nums);

            for(int i = 0, count = nums.Length - 1; i < count; i++)
            {            
                if (nums[i] == nums[i + 1])
                {
                    return true;
                }
            }

            return false;
    }
}