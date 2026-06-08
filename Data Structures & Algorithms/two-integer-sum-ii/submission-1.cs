public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int left = 0 , right= numbers.Length -1; 
        int index1 =0, index2= 0;
        while(left < right){
            int sum = numbers[right] + numbers[left];
            if(sum > target) right--;
            else if(sum < target) left ++;
            else{
                index1 =left +1; 
                index2 = right+1; 
                break;
            } 
        }

        return new int[] {index1, index2};
    }
}
