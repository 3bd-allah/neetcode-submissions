public class Solution {
    public int CharacterReplacement(string s, int k) {
        
        int left = 0, counter =0, maxVal= 0 ;
        Dictionary<char, int> map = new();

        for(int right =0; right < s.Length; right++){
            if(map.ContainsKey(s[right])){
                map[s[right]] += 1;
            }else{
                map.Add(s[right], 1);
            }

            // int? maxFreq = map.Values.Max();     // 
            
            maxVal = Math.Max(maxVal, map[s[right]]);

            while(((right - left +1) - maxVal) > k ){
                map[s[left]] -= 1; 
                left += 1; 
            }

            counter = Math.Max(counter, right - left+1);
        }

        return counter ; 
    }
}
