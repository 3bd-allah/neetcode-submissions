public class Solution {
    public bool CheckInclusion(string s1, string s2) {
    
        if(s1.Length > s2.Length) return false;

        
        Dictionary<char, int> s1Map = new();
        foreach(char c in s1){
            if(s1Map.ContainsKey(c)){
                s1Map[c] += 1;
            }else{
                s1Map.Add(c,1);
            }
        }

        int count1 = s1Map.Count();
        for(int right = 0; right < s2.Length; right++ ){
            
            Dictionary<char, int> s2Map = new();
            int count2 = 0; 

            for(int left = right; left < s2.Length; left++){
                char c = s2[left];
                if(s2Map.ContainsKey(c)) s2Map[c] +=1;
                else s2Map.Add(c,1);

                if(!s1Map.ContainsKey(c) || s1Map[c] < s2Map[c] ) break;
               
                if(s1Map[c] == s2Map[c]) count2 += 1; 

                if(count1 == count2) return true;

            }
            
        }

        return false;
    }
}
