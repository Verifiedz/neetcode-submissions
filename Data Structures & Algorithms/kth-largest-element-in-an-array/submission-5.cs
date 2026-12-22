public class Solution {

    /*
        using a priority Queue instead having to sort
        we remove the higher numbers till we reach our k value
    */
    PriorityQueue<int,int> q = new PriorityQueue<int,int>();
    public int FindKthLargest(int[] nums, int k) {

        foreach(int num in nums) q.Enqueue(num, -num);
        // [5,4,3] 1 
        while(k != 0){
            k--;
            if(k == 0) continue;
            q.Dequeue();
        }
        return q.Peek();
        
    }
}
