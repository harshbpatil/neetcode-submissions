public class Solution {
    public List<List<int>> Generate(int numRows) {
        List<List<int>> output = new List<List<int>>();
        for(int i=0; i<numRows; i++){
            List<int> currentRow = new List<int>();
            for(int j=0; j<i+1; j++){
                if(j==0 || j==i){
                    currentRow.Add(1);
                } else {
                    List<int> previousRow = output[i-1];
                    currentRow.Add(previousRow[j-1] + previousRow[j]);
                }
            }
            output.Add(currentRow);
        }
        return output;
    }
}