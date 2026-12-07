public class Solution {
    /*
        arr of stones
        stones[i] is the weight of of a stone at i

        simulation steps:
            choose two of the heaviest stones with weight x and y smash them together
            if x == y the stones are destroyed
            if x < y the stone of x is destroyed and the stone of y new weight - x 
            continue till only last remaining stone return its weight and 0 otherwise

            we take in our input and add it int the prioority queue a min heap
            however we need a max heap and to craete that we negate the priority
            so the largest will remain the root and be the ones out that way we 
            can dequeue to elemetns to be our first and second stone do the math

            and put the stone back if it exits ahve the priority queue handle its order
    */
    int first  = 0;
    int second = 0;
    public int LastStoneWeight(int[] stones) {

    PriorityQueue<int,int> pq = new PriorityQueue<int,int>();//keep inside when we want one for each instance
       //populate the queue
       foreach(int stone in stones){
        pq.Enqueue(stone, -stone);
       } 
        // 6 4 3 2 2   [2,2,1] 
       while(pq.Count > 1){
          first = pq.Dequeue();
          second = pq.Dequeue();

         if(first == second) continue;
         if(second < first) pq.Enqueue(first - second, -(first - second)); 
       }
       if(pq.Count == 0) return 0;
       return pq.Peek();
    }
}
