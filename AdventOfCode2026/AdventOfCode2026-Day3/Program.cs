namespace AdventOfCode2026_Day3;

class Program
{
    static void Main(string[] args)
    {
        // ==============
        // Day 3 - Part 1
        // ==============

        const int SIZE = 142;
        bool[,] forest = new bool[SIZE, SIZE];
        
        using (StreamReader reader = File.OpenText("input.txt"))
        {
            int i = 0;
            
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                
                for (int j = 0; j < line.Length; j++)
                {
                    forest[i, j] = line[j] == '#';
                }

                i++;
            }
        }
        
        int squares = 0;
        
        for (int i = 0; i < SIZE - 1; i++)
        {
            for (int j = 0; j < SIZE - 1; j++)
            {
                if (forest[i, j])
                {
                    // Iterating along the top edge of the square
                    for (int k = j + 1; k < SIZE; k++)
                    {
                        if (forest[i, k])
                        {
                            // If the length of the top edge would cause the side edge
                            // to extend below the bounds of the forest, stop searching
                            if (i + (k - j) >= SIZE)
                            {
                                break;
                            }
                        
                            // The coordinates of each vertex of the square can be
                            // calculated from just the position of the top two corners
                            bool bottomleft = forest[i + k - j, j];
                            bool bottomright = forest[i + k - j, k];
                        
                            // The top left and right were already checked above
                            bool square = bottomleft && bottomright;

                            if (square)
                            {
                                squares++;
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine(squares);
        
        // ==============
        // Day 3 - Part 2
        // ==============
        
        squares = 0;
        
        for (int i = 0; i < SIZE - 1; i++)
        {
            for (int j = 0; j < SIZE - 1; j++)
            {
                if (forest[i, j])
                {
                    // Iterating from the top of the forest
                    for (int k = 0; k < SIZE; k++)
                    {
                        // Iterating left from the position of the found tree
                        for (int l = j + 1; l < SIZE; l++)
                        {
                            // If there is a top-right corner, calculate the rest of the square
                            if (forest[k, l])
                            {
                                int dr = k - i;
                                int dc = l - j;
                                
                                // Ensuring each square is only counted once
                                if (dc < Math.Abs(dr) || (dc == Math.Abs(dr) && dr < 0))
                                {
                                    continue;
                                }
                                
                                int rowBR = k - dc;
                                int colBR = l + dr;

                                int rowBL = i - dc;
                                int colBL = j + dr;

                                // Checking that each calculated vertex lies entirely
                                // within the forest
                                if (rowBL < 0 || rowBL >= SIZE ||
                                    colBL < 0 || colBL >= SIZE ||
                                    rowBR < 0 || rowBR >= SIZE ||
                                    colBR < 0 || colBR >= SIZE)
                                {
                                    continue;
                                }

                                bool topleft = forest[i, j];
                                bool topright = forest[k, l];
                                bool bottomleft = forest[rowBL, colBL];
                                bool bottomright = forest[rowBR, colBR];
                                
                                if (topleft && topright && bottomleft && bottomright)
                                {
                                    squares++;
                                }
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine(squares);
    }
}