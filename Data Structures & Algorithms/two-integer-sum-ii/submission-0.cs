public class Solution
{
    public int[] TwoSum(int[] numbers, int target)
    {
        var dictionary = new Dictionary<int, int>();

        for (var i = 0; i < numbers.Length; i++)
        {
            var complement = target - numbers[i];

            if (dictionary.TryGetValue(complement, out var value))
            {
                return [value + 1, i + 1];
            }
            
            dictionary.TryAdd(numbers[i], i);
        }

        return Array.Empty<int>();
    }
}