namespace Voltix.Services.Helpers
{
    public static class TextMatch
    {
        /// <summary>How many letters have to change before the two words are the same.</summary>
        public static int Distance(string a, string b)
        {
            int[,] grid = new int[a.Length + 1, b.Length + 1];

            for (int i = 0; i <= a.Length; i++) { grid[i, 0] = i; }
            for (int j = 0; j <= b.Length; j++) { grid[0, j] = j; }

            for (int i = 1; i <= a.Length; i++)
            {
                for (int j = 1; j <= b.Length; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    int delete = grid[i - 1, j] + 1;
                    int insert = grid[i, j - 1] + 1;
                    int change = grid[i - 1, j - 1] + cost;

                    grid[i, j] = Math.Min(delete, Math.Min(insert, change));
                }
            }

            return grid[a.Length, b.Length];
        }
    }
}
