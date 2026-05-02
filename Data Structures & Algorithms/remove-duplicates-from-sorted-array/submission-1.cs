public class Solution {
    public int RemoveDuplicates(int[] nums) {
        //if the length of the array is equal to zero
        if (nums.Length == 0)
        {
            return 0;

        }
        //since the first element in the array is unique
        int write = 1;
        //iterate over the array to write unique numbers
        for(int read = 1; read < nums.Length; read++)
        {
            if(nums[read] != nums[read-1])
            {
                nums[write] = nums[read];
                write++;

            }

        }
        return write;

    }
}