/*
    there are two median calculations:

        if its odd we can just take the mid point value as  the median
        but if its even we need to take in both middle values

        3/2 round up that would be the odd medium index

    for even lengths we are gong to take the lower and upper bounds as our two numbers
    and then add then/2 that would be our median

    [1,2,3] the dataset each time  adds a number it must be sorted in the order

    brute force would be to call Array.sort each time on the data set
    before we do any calculations after each number is added.

    lets do that first and test our results


*/
public class MedianFinder {

    List<int> medianArr;
    public MedianFinder() {
       medianArr = new List<int>(); 
    }
    //Take number add it to DS
    // will use sort method on the list obj which wouild make it O(n log n)
    public void AddNum(int num) {
       medianArr.Add(num);
       medianArr.Sort(); 
    }
    /*
        this method will take our datastructure array object and run the calculation
        to find the medium based on its length and calculate for the even and odd case
        and return the current median
    */ 
    public double FindMedian() {
       var length = medianArr.Count;
       double median;
       if(length % 2 != 0){
        int mid = length /2;
        median = medianArr[mid];
       } 
       else{
             int index1 = (length/2 - 1);
             int index2 = length/2;
             int val1 = medianArr[index1];
             int val2 = medianArr[index2];
             median = (double)(val1 + val2)/2;
       }
       return median;
    }
}
