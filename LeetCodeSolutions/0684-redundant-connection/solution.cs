public class Solution {
    public int[] FindRedundantConnection(int[][] edges) {
        int n = edges.Length;
        int[] parent = new int[n + 1];
        int[] size = new int[n + 1];
        for(int i = 1; i < n + 1; i++){
            parent[i] = i;
            size[i] = 1;
        }

        foreach(var edge in edges) if(!Union(edge[0], edge[1])) return edge;

        return [];

        int Find(int x){
            if(parent[x] != x){
                parent[x] = Find(parent[x]);
            }
            return parent[x];
        }

        bool Union(int u, int v){
            int rootU = Find(u);
            int rootV = Find(v);

            if(rootU == rootV) return false;

            if(size[rootU] < size[rootV]){
                parent[rootU] = rootV;
                size[rootV] += size[rootU];
            }
            else{
                parent[rootV] = rootU;
                size[rootU] += size[rootV];
            }

            return true;
        }
    }
}
