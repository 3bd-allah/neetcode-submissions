public class Solution {
    public bool IsValid(string s) {
        if(s.Length % 2 != 0) return false ;
        var hash = new Dictionary<char, char>{
            {'[', ']'},
            {'{','}'},
            {'(',')'}
        };
        Stack<char> stack = new ();

        foreach(char c in s){
            if(c=='[' || c=='{' || c=='('){
                stack.Push(c);
            }else{
                if(stack.Count != 0 && stack.TryPop(out char res)){
                    if(hash[res] != c)
                        return false ; 
                }else {
                    return false; 
                }
            }
        }
        return stack.Count == 0;
    }
}
