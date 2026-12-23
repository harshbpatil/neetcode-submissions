public class Solution {
    public int FindMaxConsecutiveOnes(int[] nums) {
        int n = nums.Length;
        int count1 = 0;
        int count2 = 0;
        for(int i=0; i<=n-1; i++){
            if(nums[i] == 1){
                count2++;
            }
            if(count2>count1){
                count1=count2;
            }
            if(nums[i]==0){
                count2=0;
            }
        }
        return count1;
    }
}