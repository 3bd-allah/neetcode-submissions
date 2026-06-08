public class Solution {
    public int Trap(int[] height) {
         int n = height.Length; 
        if(n == 0) return 0;
        
        int l = 0, r = n-1; 
        int maxLeft = height[l], maxRight = height[r];
        int res = 0;
        while(l < r){
            if(maxLeft < maxRight){
                l++;
                maxLeft = Math.Max(maxLeft, height[l]);
                res += maxLeft - height[l];
            }else{
                r--; 
                maxRight = Math.Max(maxRight, height[r]);
                res += maxRight - height[r];
            }
        }

        return res ;
    }
}
