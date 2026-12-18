public class Solution {
    public IList<string> GenerateParenthesis(int n) {
        var result = new List<string>();
        var combination = new StringBuilder(n * 2);

        Backtrack(0, 0);

        return result;

        void Backtrack(int open, int close) {
            if (combination.Length == n * 2) {
                result.Add(combination.ToString());
                return;
            }

            if (open < n) {
                combination.Append('(');
                Backtrack(open + 1, close);
                combination.Length--;
            }

            if (close < open) {
                combination.Append(')');
                Backtrack(open, close + 1);
                combination.Length--;
            }
        }
    }
}
