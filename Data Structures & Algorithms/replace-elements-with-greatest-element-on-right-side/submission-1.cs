public class Solution {
    public int[] ReplaceElements(int[] arr) {
        if(arr.Length == 1) return [-1];
        int n = arr.Length;
        int highest = arr[n-1];
        for(int i=n-2; i>=0; i--){
            int temp = arr[i];
            arr[i]=highest;
            if(temp>highest){
                highest=temp;
            }
        }
        arr[n-2]=arr[n-1];
        arr[n-1]=-1;
        return arr;
    }
}