public class Solution {

    /*
      K closest points to origin

      given 2-D arr of points
        each entry of points[i] represent a coordinate system
      given integer K

      return the kth closest points to the origin

      the distance between two points euclidean distance

      since we are returning the points we are comparing to the origin

      the number of k determines how many points we are accepting in the final answer

      we can define the euclidean distance calculation in a helper by passing in the points

      we can just do Square root of x^2 + y^2 to get the squared distance

    
    long euclideanDistance = ((long)x,(long)y) => x*x +y*y; 

    we use are going to use a heap maxHeap priorityQueue 

    where the larger entries will have higher prioity and will be removed first

    so that we only keep the lower distances

    we are going to store the euclidean distance in the priority queue, and then only the larger ones will remain and be removed depending on th

    The brute force:
    iterate calculate all of the distances, then sort and take the kth smallest ones

    this would result in n for the first iteration

    and log n for the sorting so O(n logn)

    approach 1:
        iterate through the list calculate and add to max-heap
        after we remove k times

    var q = PriorityQueue<int[][]>();
    var res = [][];

    public int[][] KClosest(int[][] points, int k) {

        foreach(var point in points){

            var point1 = point[0];
            var point2 = point[1];

            var EuclideanDistance = (long(point1),long(point2)) => point1*point1 + point2*point2;

            q.Enqueue(point, - EuclideanDistance);// makes the larger points higher 

        }

        for(int i = 0; i < k; i++){

           
           res[i] = q.Dequeue();
        }

        return res;
    }

}
    */
//we changes to min heap= since we are returning lower points based on pro
    PriorityQueue<int[],long> q = new PriorityQueue<int[],long>();
    public int[][] KClosest(int[][] points, int k) {

       int[][] res =  new int[k][];
       foreach(int[] point in points){

         int x = point[0];
         int y = point[1];

         long eDistance =  (long)x*(long)x + (long)y*(long)y;

         q.Enqueue(point,eDistance);
       } 
       for(int i = 0; i < k; i++){
        
        var entry = q.Dequeue();//int[]
        res[i] = entry;
       }

       return res;
    }
}
