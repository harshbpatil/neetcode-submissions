public class Solution {
    public string LongestCommonPrefix(string[] strs) {
       int n = strs.Length;
       if(n==1) return strs[0];
       string output = "";
       string str = strs[0];
       for(int i=1; i<n; i++){
        if(strs[i] == ""){
            return "";
        }
        int smallestLength = str.Length>=strs[i].Length?strs[i].Length:str.Length;
        if(output.Length>0){
            if(strs[i].Length<output.Length){
                smallestLength = strs[i].Length;
            } 
            else{
                smallestLength=output.Length;
            } 
            output="";
        }
        for(int j=0; j<smallestLength; j++){
            if(str[j]==strs[i][j]){
                output = output + str[j];
            } else {
                break;
            }
        }
        if(output=="") return output;
       }
       return output; 
    }
}