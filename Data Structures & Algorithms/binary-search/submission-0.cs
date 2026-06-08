public class Solution {
    public int Search(int[] nums, int target) {
        int high = nums.Length-1, low = 0 ; 
        while(low <= high){
            int mid = low + (high - low) /2 ;
            if(nums[mid] < target) low = mid +1 ; 
            else if(nums[mid] > target) high = mid -1;  
            else return mid; 
        }
        return -1;
    }
}
