public class Solution {
    public int LongestConsecutive(int[] nums) {
         HashSet<int> store = new(nums);
       int longest =0 ; 

       foreach(int num in store){
            if(!store.Contains(num-1)){
                // this number is a starter of a sequance
                int length =1 ;
                while(store.Contains(num+length)){
                    length ++;
                }
                // update longest sequence
                longest = Math.Max(longest, length);
            }
       }
        return longest ;
    }
}
