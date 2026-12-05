namespace AdventOfCode2026_Day4;

class Program
{
    static void Main(string[] args)
    {
        // ==============
        // Day 4 - Part 1
        // ==============
        
        List<char[]> barcodes = new List<char[]>();

        using (StreamReader reader = File.OpenText("input.txt"))
        {
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                barcodes.Add(line.ToCharArray());
            }
        }

        int instructions = 0;
        string shortest;
        
        foreach (char[] barcode in barcodes)
        {
            shortest = FindShortestInstructionSequence(barcode);
            instructions += shortest.Length;
        }

        Console.WriteLine(instructions);
        
        // ==============
        // Day 4 - Part 2
        // ==============
        
        int totalCharacters = barcodes.Sum(barcode => barcode.Length);
        int offset = 0;
        
        char[] code = new char[totalCharacters];
        
        foreach (char[] barcode in barcodes)
        {
            Array.Copy(barcode, 0, code, offset, barcode.Length);
            offset += barcode.Length;
        }

        shortest = FindShortestInstructionSequence(code);
        instructions = shortest.Length;

        Console.WriteLine(instructions);
    }

    static string FindShortestInstructionSequence(char[] barcode)
    {
        List<char> shortened = new List<char>();

        // Iteratively try longer and longer sequences, until one is found that works
        for (int i = 0; i < barcode.Length; i++)
        {
            // Trying a sequence of length i
            shortened = barcode.ToList().GetRange(0, i + 1);

            bool valid = true;

            for (int j = 0; j < barcode.Length; j++)
            {
                // If the character at this position is a '?' it can be safely ignored
                bool variable = barcode[j] == '?';

                // The shortened code can be looped infinitely,
                // so the index within the loop is found
                int shortIndex = j % shortened.Count;

                if (shortened[shortIndex] == barcode[j] || variable)
                {
                    continue;
                }
                
                // Either the shortened code contains a '?' which can be replaced
                if (shortened[shortIndex] == '?')
                {
                    shortened[shortIndex] = barcode[j];
                }
                
                // Or, the shortened code is invalid
                else
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
            {
                continue;
            }

            break;
        }

        return new string(shortened.ToArray());
    }
}