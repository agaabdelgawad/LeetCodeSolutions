public class Solution {
    public IList<IList<string>> AccountsMerge(IList<IList<string>> accounts) {
        int n = accounts.Count;
        int[] parent = new int[n];
        int[] size = new int[n];

        for (int i = 0; i < n; i++) {
            parent[i] = i;
            size[i] = 1;
        }

        // 1. Union account indices via shared emails (HashMap bridge)
        var emailToAccount = new Dictionary<string, int>();
        for (int i = 0; i < n; i++) {
            var account = accounts[i];
            for (int j = 1; j < account.Count; j++) {
                string email = account[j];
                if (emailToAccount.TryGetValue(email, out int existingIndex)) {
                    Union(i, existingIndex);
                } else {
                    emailToAccount[email] = i;
                }
            }
        }

        // 2. Group unique emails under their root account index using Find
        var mergedGroups = new Dictionary<int, List<string>>();
        foreach (var (email, accountIndex) in emailToAccount) {
            int root = Find(accountIndex);
            if (!mergedGroups.TryGetValue(root, out var emails)) {
                emails = new List<string>();
                mergedGroups[root] = emails;
            }
            emails.Add(email);
        }

        // 3. Sort emails in ASCII order and prepend the account name with pre-sized lists
        var result = new List<IList<string>>(mergedGroups.Count);
        foreach (var (root, emails) in mergedGroups) {
            emails.Sort(StringComparer.Ordinal);

            var mergedAccount = new List<string>(emails.Count + 1);
            mergedAccount.Add(accounts[root][0]);
            mergedAccount.AddRange(emails);
            result.Add(mergedAccount);
        }

        return result;

        int Find(int x) {
            if (parent[x] != x) {
                parent[x] = Find(parent[x]);
            }
            return parent[x];
        }

        void Union(int u, int v) {
            int rootU = Find(u);
            int rootV = Find(v);
            if (rootU == rootV) return;

            if (size[rootU] < size[rootV]) {
                parent[rootU] = rootV;
                size[rootV] += size[rootU];
            } else {
                parent[rootV] = rootU;
                size[rootU] += size[rootV];
            }
        }
    }
}
