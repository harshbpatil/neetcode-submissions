public class Solution {
    public int CountSeniors(string[] details) {
        int n = details.Length;
        int count = 0;
        for(int i=0; i<=n-1; i++){
            if(int.Parse(details[i].Substring(11,2)) > 60){
                count++;
            }
        }
        return count;
    }
}