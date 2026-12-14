public class Solution {
    public bool hasDuplicate(int[] nums) {
        int length = nums.Length;
        if(length == 0 || length == 1) return false;
        Dictionary<int, int> seen = new Dictionary<int, int>();
        for(int i=0; i<=length-1; i++){
            if(seen.ContainsKey(nums[i])){
                return true;
            }
            seen[nums[i]] = 1;
        }
        return false;

    }
}