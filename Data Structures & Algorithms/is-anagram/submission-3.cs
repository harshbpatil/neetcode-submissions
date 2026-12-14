public class Solution {
    public bool IsAnagram(string s, string t) {
        int sLength = s.Length;
        int tLength = t.Length;
        if(sLength != tLength) return false;
        Dictionary<char, int> sFreq = new Dictionary<char, int>();
        Dictionary<char, int> tFreq = new Dictionary<char, int>();
        
        //sFreq 
        for(int i = 0; i <= sLength-1 ; i++){
            if(sFreq.ContainsKey(s[i])){
                sFreq[s[i]]++;
            } else { 
                sFreq[s[i]] = 1; 
            }
            
        }

        //tFreq
        for(int i = 0; i <= tLength-1 ; i++){
            if(tFreq.ContainsKey(t[i])){
                tFreq[t[i]]++;
            } else {
                tFreq[t[i]] = 1;
            }
            
        }

        foreach(var item in sFreq){
            if(!tFreq.ContainsKey(item.Key)){
                return false;
            }

            if(tFreq[item.Key] != item.Value){
                return false;
            }
        }
        return true; 
    }
}
