public class Solution {
    public int CharacterReplacement(string s, int k) {
        int[] counts = new int[26];
        int maxFreq = 0;
        int l = 0;

        for (int r = 0; r < s.Length; r++) {
            maxFreq = Math.Max(maxFreq, ++counts[s[r] - 'A']);

            if ((r - l + 1) - maxFreq > k) {
                counts[s[l] - 'A']--;
                l++;
            }
        }

        return s.Length - l;
    }
}
