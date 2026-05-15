public class Solution {
    public int MaxArea(int[] heights) {
        int l = 0;
        int r = heights.Length - 1;
        int maxArea = 0; 
        while(l < r)
        {
            int Width = (r - l);
            int minHeight = Math.Min(heights[r], heights[l]);
            int Area = Width * minHeight;
            maxArea = Math.Max(maxArea, Area);
            if(heights[l] < heights[r])
            {
                l++;

            }
            else if(heights[r] < heights[l])
            {
                r--;
            }
            else if(heights[r] == heights[l])
            {
                r--;

            }
            


        }
        return maxArea;
        
    }
}
