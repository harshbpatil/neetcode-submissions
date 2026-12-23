public class Solution {
    public int CountSeniors(string[] details) {
        int n = details.Length;
        int count = 0;
        for(int i=0; i<=n-1; i++){
            if(details[i][11] > '6' || (details[i][11] == '6' && details[i][12] > '0')){
                count++;
            }
        }
        return count;
    }
}