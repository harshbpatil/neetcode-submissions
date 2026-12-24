class Solution {
    public int countSeniors(String[] details) {
        int n = details.length;
        int count = 0;
        for(int i=0; i<n; i++){
            if((details[i].charAt(11)=='6' && details[i].charAt(12)>'0') || details[i].charAt(11)>'6'){
                count++;
            }
        }
        return count;
    }
}
