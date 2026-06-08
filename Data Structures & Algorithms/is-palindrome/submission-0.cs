public class Solution {
    public bool IsPalindrome(string s) {
        int left = 0, right =s.Length-1;

        while (left < right){
            
            if( !IsAlphaNumeric(s[left]))
            {
                left++;
                continue; 
            }
            if(!IsAlphaNumeric(s[right])){
                right--;
                continue;
            }
            if(Char.ToLower(s[left]) != Char.ToLower(s[right])) return false; 
            left++;
            right--;
        }
        return true ;
    }


    public bool IsAlphaNumeric(char c){
        return (int)Char.ToLower(c) >=48 && (int)Char.ToLower(c) <= 57 || 
                (int)Char.ToLower(c) >= 97 && (int)Char.ToLower(c) <=122 ;    
    }
}
