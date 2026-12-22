public class Solution {
/*
    queue min heap -> [smaller out first]
    max heap -> [larger out first]
    for prio queue not a FIFO queue

    question:

        unsorted arr of integers and int k 

        return the kth largest number in the array

        brute force approach is to sort the array and iterate till k matches 

        lets try that ifst
        Array.Sort() modifies the array on the spot
*/

    public int FindKthLargest(int[] nums, int k) {

      Array.Sort(nums);
        // [1,2,3,4,5]

        for(int i = nums.Length - 1; i >= 0; i--){
            k--; 
            if(k == 0) return nums[i];
        }

      return 0;
        
    }
}
