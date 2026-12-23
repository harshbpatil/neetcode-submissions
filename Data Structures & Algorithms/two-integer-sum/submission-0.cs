public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int n = nums.Length;
        if(n==2) return [0,1];
        Dictionary<int, int> seen = new Dictionary<int, int>();
        for(int i=0; i<=n-1; i++){
            int complement = target - nums[i];
            if(seen.ContainsKey(complement)){
                return new int[] {seen[complement],i};
            }
            seen[nums[i]]=i;
        }
        return [];
    }
}
