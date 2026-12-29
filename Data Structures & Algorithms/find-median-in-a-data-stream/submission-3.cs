/*
 soltion 2 keeping the same find medium method structuer
 but we are going to use 2 heap method

 to instead use to reduce the time complexity of addNum

 if we use a two heap structuer we can a have a max and min heap
 prio queue that will each keep track of different values

        we create the prio queues

        PriorityQueue<int> max-heap = new PriorityQueue<int>();

        PriorityQueue<int> min-heap = new PriorityQueue<int>();

        we need to create the logic in the add method 

        public void AddNum(int num){
        
            // if there are no elements in any of the heaps we add to the max heap first
            if(max-heap.Count == 0 && min-heap.Count == 0){
            max-heap.Enqueue(num);
            }
            //then we need to add the numbers and have them organize themselves 
            else{
                max-heap.Enqueue(num)// add it to the max-heap first and add the /////larger to min
                min-heap.Enqueue(max-heap.Dequeue());

                if(max-heap.Count > min-heap.Count + 1) min-heap.Enqueue(max-heap.Dequeue());
                if(min-heap.Count > max-heap.Count) max-heap.Enqueue(min-heap.Dequeue());
            } 
        }
        public double FindMedian(){
            if(max-heap.Count > min-heap.Count){
            //odd polarity
                return max-heap.Peek();
            }
            return (max-heap.Peek() + min-heap.Peek())/2.0;
        }
*/
public class MedianFinder {

    PriorityQueue<int,int> maxHeap;
    PriorityQueue<int,int> minHeap;

    public MedianFinder() {
       maxHeap = new PriorityQueue<int,int>();
       minHeap = new PriorityQueue<int,int>();
    }
    
    public void AddNum(int num) {
        int moved = 0;
       if(maxHeap.Count == 0 && minHeap.Count == 0){
            maxHeap.Enqueue(num,-num);
       } 
       else{
        maxHeap.Enqueue(num,-num);
         moved = maxHeap.Dequeue();
        minHeap.Enqueue(moved,moved);
            if(maxHeap.Count > minHeap.Count + 1){
                 moved = maxHeap.Dequeue();
                minHeap.Enqueue(moved, moved);        
            }
            if(minHeap.Count > maxHeap.Count){
                moved = minHeap.Dequeue();
                maxHeap.Enqueue(moved,-moved);
            }
       }
    }
    
    public double FindMedian() {
        if(maxHeap.Count == 0){
            return 0.0;
        }
        if(maxHeap.Count > minHeap.Count){
            return maxHeap.Peek();
        }
        return (maxHeap.Peek() + minHeap.Peek())/2.0;
    }
}
