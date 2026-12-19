public class Solution {
    public IList<IList<int>> CombinationSum2(int[] candidates, int target) {
        Array.Sort(candidates);
        var result = new List<IList<int>>();
        var combination = new List<int>();

        Backtrack(0, 0);

        return result;

        void Backtrack(int startIndex, int currentSum) {
            if (currentSum == target) {
                result.Add(new List<int>(combination));
                return;
            }

            for (int i = startIndex; i < candidates.Length; i++) {
                if (i > startIndex && candidates[i] == candidates[i - 1]) continue;

                int nextSum = currentSum + candidates[i];
                if (nextSum > target) break;

                combination.Add(candidates[i]);
                Backtrack(i + 1, nextSum);
                combination.RemoveAt(combination.Count - 1);
            }
        }
    }
}
