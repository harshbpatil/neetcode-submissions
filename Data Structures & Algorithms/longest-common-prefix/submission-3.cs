public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        string str = strs[0];
        int matchedLength = str.Length;

        for (int i = 1; i < strs.Length; i++) {
            int j = 0;

            while (j < matchedLength &&
                   j < strs[i].Length &&
                   str[j] == strs[i][j]) {
                j++;
            }

            matchedLength = j;

            if (matchedLength == 0) {
                return "";
            }
        }

        return str.Substring(0, matchedLength);
    }
}