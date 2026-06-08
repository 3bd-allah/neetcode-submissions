public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int left =0 , counter =0;
        HashSet<char> set = new();

        for(int right =0 ; right < s.Length; right ++){
            while(set.Contains(s[right])){
                set.Remove(s[left]);
                left++;
            }
            set.Add(s[right]);
            counter = Math.Max(counter, right - left +1);
        }
        return counter; 
    }
}
