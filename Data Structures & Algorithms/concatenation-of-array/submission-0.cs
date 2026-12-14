public class Solution {
    public int[] GetConcatenation(int[] nums) {
        int length = nums.Length;
        int[] ans = new int[(2*length)];
        for(int i=0; i<=(2*length)-1; i++){
            if(i<length){
                ans[i] = nums[i];
            } 
            if(i>=length) {
                ans[i] = nums[i - length];
            }
        }
        return ans;
    }
}