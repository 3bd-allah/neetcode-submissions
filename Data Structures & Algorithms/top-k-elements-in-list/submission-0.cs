public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> map = new();
        
        foreach(int i in nums){
            if(map.ContainsKey(i)) map[i]++;
            else map [i] =1 ;
        }

        PriorityQueue <int, int> pq = new();
        foreach(int key in map.Keys){
            pq.Enqueue(key, map[key]);
            if(pq.Count > k) pq.Dequeue();
        }

        int[] arr = new int[k];
        int i2 = k; 

        while(pq.Count > 0){
            arr[--i2] = pq.Dequeue();
        }
        return arr ;
    }
}
