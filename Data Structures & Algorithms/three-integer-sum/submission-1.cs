public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        // two pointers technique works only on sorted array
        Array.Sort(nums);
        List<List<int>> result = new();

        for(int i=0; i < nums.Length; i++){
            if(nums[i] > 0 ) break;
            if(i > 0 && nums[i] == nums[i-1] ) continue;
            int l = i+1, r = nums.Length -1;

            while(l < r){
                int threeSum = nums[i] + nums[l]+ nums[r];
                if(threeSum < 0)
                    l++;
                else if (threeSum > 0)
                    r--; 
                else{
                    result.Add(new List<int>(){nums[i],nums[l],nums[r]});
                    l++;
                    while(l < r && nums[l] == nums[l-1])
                        l++;

                }
            } 


        }

        return result ; 
    }
}
