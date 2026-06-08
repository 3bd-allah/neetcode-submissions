public class Solution {
    public string MinWindow(string s, string t) {
        
        if(t.Length > s.Length) return "";

        Dictionary<char, int> tMap = new();
        foreach(char c in t){
            if(tMap.ContainsKey(c)){
                tMap[c] += 1;
            }else {
                tMap[c] = 1; 
            }
        }
        int need= tMap.Count, have= 0, left =0;
        int[] res = new int[2];
        int resLen = int.MaxValue;
        Dictionary<char, int> window = new();
        for(int right =0; right < s.Length; right++){
            char c = s[right];
            if(tMap.ContainsKey(c)){
                if(window.ContainsKey(c)) window[c] += 1;
                else window[c] = 1; 
            }
            if(window.ContainsKey(c) && tMap[c] == window[c]) have++;

            while(have == need){

                if((right- left +1) < resLen){
                    res[0] = left; 
                    res[1] = right; 
                    resLen = right - left +1; 
                }

                if(window.ContainsKey(s[left])) {
                    window[s[left]] -= 1; 
                    if(window[s[left]] < tMap[s[left]]){
                        have -= 1; 
                    } 
                } else {
                    left += 1; 
                    continue; 
                }

                left += 1; 
            }

        }
        
        return resLen == int.MaxValue ? "" : s.Substring(res[0], resLen);
    }
}
