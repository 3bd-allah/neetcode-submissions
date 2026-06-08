public class Solution {
    public bool IsAnagram(string s, string t) {
        
        if(s.Length != t.Length) return false; 

        Dictionary<char, int> tMap = new();
        for(int i =0 ; i < t.Length; i ++){
            if(tMap.ContainsKey(t[i])) tMap[t[i]] ++;
            else tMap[t[i]] = 1; 
        }   
        int need = tMap.Count; 
        int have =0 ;

        Dictionary<char, int> sMap = new();
        foreach(char c in s){
            if(sMap.ContainsKey(c)) sMap[c] ++;
            else sMap[c] =1; 

            if(tMap.ContainsKey(c) && tMap[c] == sMap[c]) have ++; 
        }

        return have == need ;
    }
}
