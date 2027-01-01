namespace AiExercises;

// Adadaki bağlı '1' hücrelerini tek parça sayar ('0' hücreler sudur ve ayırır).
// Zaman: O(rows * cols), Bellek: O(rows * cols) (en kötü durumda rekürsiyon stack'i)
public static class NumberOfIslands
{
    // Her '1' hücresinden başlayıp flood fill ile bağlı tüm '1' hücrelerini
    // '0'a çevirir (girdi grid'ini değiştirir), bulunan her ada için sayaç artar.
    public static int CountIslands(char[][] grid)
    {
        int count = 0;

        for (int r = 0; r < grid.Length; r++)
            for (int c = 0; c < grid[r].Length; c++)
                if (grid[r][c] == '1')
                {
                    count++;
                    FloodFill(grid, r, c);
                }

        return count;
    }

    private static void FloodFill(char[][] grid, int r, int c)
    {
        if (grid[r][c] == '0')
            return;

        grid[r][c] = '0';

        if (r + 1 < grid.Length) FloodFill(grid, r + 1, c);
        if (r > 0) FloodFill(grid, r - 1, c);
        if (c + 1 < grid[r].Length) FloodFill(grid, r, c + 1);
        if (c > 0) FloodFill(grid, r, c - 1);
    }
}
