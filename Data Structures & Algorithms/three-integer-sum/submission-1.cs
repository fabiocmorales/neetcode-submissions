public class Solution
{
    public List<List<int>> ThreeSum(int[] nums)
    {
        Array.Sort(nums);
        var result = new HashSet<List<int>>(new ListComparer());

        for (var i = 0; i < nums.Length - 2; i++)
        {
            var target = nums[i] * -1;
            var j = i + 1;
            var k = nums.Length - 1;

            while(j < k)
            {
                var sum = nums[j] + nums[k];

                if (sum == target)
                {
                    result.Add([nums[i], nums[j], nums[k]]);
                    j++;
                }
                else if (sum < target)
                {
                    j++;
                }
                else
                {
                    k--;
                }
            }
        }

        return [.. result];
    }
}

public class ListComparer : IEqualityComparer<List<int>>
{
    public bool Equals(List<int> x, List<int> y)
    {
        if (x == null || y == null) return false;
        if (x.Count != y.Count) return false;
        for (int i = 0; i < x.Count; i++)
        {
            if (x[i] != y[i]) return false;
        }
        return true;
    }

    public int GetHashCode(List<int> obj)
    {
        if (obj == null) return 0;
        int hash = 17;
        foreach (var item in obj)
        {
            hash = hash * 31 + item.GetHashCode();
        }
        return hash;
    }
}