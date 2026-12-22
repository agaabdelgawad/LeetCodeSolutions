public class Solution {
    public bool WordBreak(string s, IList<string> wordDict) {
        int n = s.Length;
        bool[] dp = new bool[n + 1];
        dp[0] = true;

        for(int i = 1; i <= n; i++){
            foreach(string word in wordDict){
                var wordLength = word.Length;

                if(wordLength <= i && dp[i - wordLength] && s.AsSpan(i - wordLength, wordLength).SequenceEqual(word)){
                    dp[i] = true;
                    break;
                }
            }
        }

        return dp[n];
    }
}
