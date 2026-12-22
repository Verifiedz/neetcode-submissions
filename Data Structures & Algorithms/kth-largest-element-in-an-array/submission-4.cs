public class Solution {
    /*
        array sorted method Fast return
    */
    public int FindKthLargest(int[] nums, int k) {
        
        Array.Sort(nums);

        return nums[nums.Length - k];
    }
}
