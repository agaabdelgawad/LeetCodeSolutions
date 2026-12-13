public class Solution {
    private static readonly (int dr, int dc)[] Directions = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    public int OrangesRotting(int[][] grid) {
        if (grid == null || grid.Length == 0 || grid[0].Length == 0) return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;
        int freshCount = 0;
        var queue = new Queue<(int r, int c)>();

        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 2) queue.Enqueue((r, c));
                else if (grid[r][c] == 1) freshCount++;
            }
        }

        int minutes = 0;

        while (queue.Count > 0 && freshCount > 0) {
            minutes++;
            int count = queue.Count;

            while (count-- > 0) {
                var (r, c) = queue.Dequeue();

                foreach (var (dr, dc) in Directions) {
                    int nr = r + dr;
                    int nc = c + dc;

                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] == 1) {
                        grid[nr][nc] = 2;
                        freshCount--;
                        queue.Enqueue((nr, nc));
                    }
                }
            }
        }

        return freshCount == 0 ? minutes : -1;
    }
}
