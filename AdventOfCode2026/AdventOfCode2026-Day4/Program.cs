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

        foreach (char[] barcode in barcodes)
        {
            int barcodeInstructions = barcode.Length;

            // Iteratively try longer and longer sequences, until one is found that works
            for (int i = 0; i < barcode.Length; i++)
            {
                // Trying a sequence of length i
                List<char> shortened = barcode.ToList().GetRange(0, i + 1);       
                
                bool valid = true;
                
                for (int j = 0; j < barcode.Length; j++)
                {
                    // If the character at this position is a '?' it can be safely ignored
                    bool variable = barcode[j] == '?';
                    
                    // The shortened code can be looped infinitely, so the index
                    // within the loop is found
                    int shortIndex = j % shortened.Count;
                    
                    if (shortened[shortIndex] != barcode[j] && !variable)
                    {
                        // If the shortened code contains a '?' it can be swapped
                        // with the value in the full code at the complete index
                        // to ensure that invalid short codes are not counted
                        if (shortened[shortIndex] == '?')
                        {
                            shortened[shortIndex] = barcode[j];
                        }
                        // If it's not possible to swap a '?' for the corresponding
                        // value in the full code, the short code is not valid,
                        // and checking can stop
                        else
                        {
                            valid = false;
                            break;
                        }
                    }
                }

                if (!valid)
                {
                    continue;
                }
                
                barcodeInstructions = shortened.Count;
                break;
            }
            
            instructions += barcodeInstructions;
        }

        Console.WriteLine(instructions);
        
        // ==============
        // Day 4 - Part 2
        // ==============
        
        List<char> code = new List<char>();
        
        foreach (char[] barcode in barcodes)
        {
            code.AddRange(barcode);
        }
        
        instructions = code.Count;
        
        for (int i = 0; i < code.Count; i++)
        {
            List<char> shortened = code.ToList().GetRange(0, i + 1);       
                
            bool valid = true;
            
            for (int j = 0; j < code.Count; j++)
            {
                bool variable = code[j] == '?';
                int shortIndex = j % shortened.Count;    
                
                if (shortened[shortIndex] != code[j] && !variable)
                {
                    if (shortened[shortIndex] == '?')
                    {
                        shortened[shortIndex] = code[j];
                    }
                    else
                    {
                        valid = false;
                        break;
                    }
                }
            }

            if (!valid)
            {
                continue;
            }
            
            instructions = shortened.Count;
            break;
        }
        
        Console.WriteLine(instructions);
    }
}