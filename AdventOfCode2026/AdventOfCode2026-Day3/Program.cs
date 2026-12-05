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
        
        // Iterating vertically down the rows of the forest to check for a tree
        for (int i = 0; i < SIZE - 1; i++)
        {
            // Iterating horizontally along each row to check for a tree
            for (int j = 0; j < SIZE - 1; j++)
            {
                // If a tree is found, iterate horizontally, and try to find another tree
                if (forest[i, j])
                {
                    for (int k = j + 1; k < SIZE; k++)
                    {
                        // If there is no top-right corner, ignore this position
                        if (!forest[i, k])
                        {
                            continue;
                        }
                        
                        // If there is a top-right corner, calculate the rest of the square
                        bool square = CheckForSquare((i, j), (i, k), forest);
                        squares += square ? 1 : 0;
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
                            // If there is no top-right corner, ignore this position
                            if (!forest[k, l])
                            {
                                continue;
                            }
                            
                            // If there is a top-right corner, calculate the rest of the square
                            bool square = CheckForSquare((i, j), (k, l), forest);
                            squares += square ? 1 : 0;
                        }
                    }
                }
            }
        }

        Console.WriteLine(squares);
    }

    static bool CheckForSquare((int row, int col) topleft, (int row, int col) topright, bool[,] forest)
    {
        const int SIZE = 142;
        
        int dr = topright.row - topleft.row;
        int dc = topright.col - topleft.col;
                                
        // Ensuring each square is only counted once
        if (dc < Math.Abs(dr) || (dc == Math.Abs(dr) && dr < 0))
        {
            return false;
        }
                                
        int rowBR = topright.row - dc;
        int colBR = topright.col + dr;

        int rowBL = topleft.row - dc;
        int colBL = topleft.col + dr;

        // Checking that each calculated vertex lies entirely within the forest
        if (rowBL is < 0 or >= SIZE || colBL is < 0 or >= SIZE ||
            rowBR is < 0 or >= SIZE || colBR is < 0 or >= SIZE)
        {
            return false;
        }
        
        bool bottomleft = forest[rowBL, colBL];
        bool bottomright = forest[rowBR, colBR];
                                
        return bottomleft && bottomright;
    }
}