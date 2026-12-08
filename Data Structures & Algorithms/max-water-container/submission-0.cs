public class Solution
{
    public int MaxArea(int[] heights)
    {
        var maxArea = 0;
        var left = 0;
        var right = heights.Length - 1;

        while (left < right)
        {
            var area = (right - left) * Math.Min(heights[left], heights[right]);
            maxArea = Math.Max(maxArea, area);
            if (heights[left] < heights[right])
                left++;
            else if(heights[left] > heights[right])
                right--;
            else
            {
                if (heights[left + 1] > heights[right - 1])
                    left++;
                else
                    right--;
            }
        }

        return maxArea;
    }
}