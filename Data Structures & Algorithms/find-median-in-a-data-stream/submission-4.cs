

//refined Solution
public class MedianFinder {
    private readonly PriorityQueue<int, long> maxHeap;
    private readonly PriorityQueue<int, long> minHeap;

    public MedianFinder() {
        maxHeap = new PriorityQueue<int, long>();
        minHeap = new PriorityQueue<int, long>();
    }

    public void AddNum(int num) {
        maxHeap.Enqueue(num, -(long)num);

        int movedToMin = maxHeap.Dequeue();
        minHeap.Enqueue(movedToMin, movedToMin);

        if (minHeap.Count > maxHeap.Count) {
            int movedToMax = minHeap.Dequeue();
            maxHeap.Enqueue(movedToMax, -(long)movedToMax);
        }
    }

    public double FindMedian() {
        if (maxHeap.Count == 0) {
            return 0.0;
        }
        if (maxHeap.Count > minHeap.Count) {
            return maxHeap.Peek();
        }
        return ((long)maxHeap.Peek() + minHeap.Peek()) / 2.0;
    }
}