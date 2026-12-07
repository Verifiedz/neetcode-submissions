public class KthLargest {

/*
    kth largest from a stream of vals
    this means both the highest val # and also the highest index 

    we need to use a min-heap a prio queue in which we remove the numbers that are lower
    or have a smaller index and only keep the largest number


    [1,2,3,4,5]

    enter pq - > [1,2,3,4,5] min heap so the smallest number leaves first


    we need to see when k is reached and only have  that amount in the heap

    after the count has reached that number any new numbers taht 

    we add we need to see if it larger than the min-heap if it is and the there is room
    for more we can planly add otherwise we dequeue untill the condition is resatisified

*/

    int k = 0;
    PriorityQueue<int,int> pq;
    public KthLargest(int k, int[] nums) {
       this.k = k;
       pq = new PriorityQueue<int,int>();
       
       foreach(int num in nums){
         Add(num);
       }
    }
    
    public int Add(int val) {

        pq.Enqueue(val,val);

        while(pq.Count > k){
            pq.Dequeue();
        }
        return pq.Peek();
    }
}
