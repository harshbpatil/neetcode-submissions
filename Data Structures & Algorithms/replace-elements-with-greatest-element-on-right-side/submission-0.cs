public class Solution {
    public int[] ReplaceElements(int[] arr) {
        if(arr.Length == 1) return [-1];
        for(int i=0; i<=arr.Length-2; i++){
            int highest = 0;
            for(int j=i+1; j<arr.Length;j++){
                if(arr[j]>highest){
                    highest=arr[j];
                }
            }
            arr[i]=highest;
        }
        arr[arr.Length-1] = -1;
        return arr;
    }
}