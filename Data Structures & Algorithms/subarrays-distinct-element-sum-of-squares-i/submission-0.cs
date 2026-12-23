public class Solution {
    public int SumCounts(IList<int> nums) {
         int n = nums.Count;
    if(n==1) return 1;
    int sum = 0;
    for(int i=0; i<=n-1; i++){
         bool[] seen = new bool[101];
         int DistinctCount = 0;
          for(int j=i; j<=n-1; j++){
                if(seen[nums[j]]== false){
                    seen[nums[j]] = true;
                    DistinctCount++;
                }
                sum = sum +     (DistinctCount                                                      *                    DistinctCount);
}
}
return sum;
    }
}
