namespace AdventOfCode2026_Day8;

class Program
{
    static void Main(string[] args)
    {
        // ==============
        // Day 8 - Part 1
        // ==============

        string seed = "";
        long start = 0;
        int length = 0;
        
        using (StreamReader reader = File.OpenText("input.txt"))
        {
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();

                if (line[..5] == "Seed:")
                {
                    seed = line[6..];
                }
                else if (line[..15] == "Password start:")
                {
                    start = long.Parse(line[16..]);
                }
                else if (line[..16] == "Password length:")
                {
                    length = int.Parse(line[17..]);
                }
            }
        }

        string password = seed;

        // Naively generating the password by directly applying the algorithm
        for (int n = 1; password.Length < start + length; n++)
        {
            string append = password.Substring(n - 1, n);
            password += new string(append.Reverse().ToArray());
        }

        password = password.Substring((int)start - 1, length);
        Console.WriteLine(password);
        
        // ==============
        // Day 8 - Part 2
        // ==============

        start += 100000000000000;
        long lastIndex = start + length - 1;
        long generatedLength = seed.Length;
        long iteration = 0;
        password = "";

        // Calculating the length of the final string used to get the password
        while (generatedLength <= lastIndex)
        {
            iteration++;
            generatedLength += iteration;
        }

        // Calculate each character in the password
        for (int i = 0; i < length; i++)
        {
            // The position of the character we want in the string generated from the seed
            long position = start + i - 1;
            
            // Finding the character at that position
            char next = CharAtPosition(seed, position, iteration, generatedLength);
            
            password += next;
        }

        Console.WriteLine(password);
    }

    static char CharAtPosition(string seed, long position, long iteration, long currentLength)
    {
        // The length of the password at any given iteration N is given by a simple
        // sequence, which can be unrolled into a single calculation, using the
        // formula for the sum of integers from 1 to N 
        
        // L(N) = L(N - 1) + N
        // L(N) = L(0) + N(N - 1)/2
        
        // There are then two possibilities for the position of the character in
        // the previous iteration at any given iteration. Either the position lies
        // within the string generated in the previous iteration, p < L(N - 1),
        // and nothing needs to be calculated for this iteration, or it lies within
        // the string generated in the current iteration, in which case the position
        // in the previous iteration is given by p' = 2n - 2 - (p - L(N - 1)). 
        
        // Look backwards through the iterations
        for (long i = iteration; i >= 1; i--)
        {
            long previousLength = currentLength - i;

            // If the character would lie within the new value of the generated
            // password, calculate the position in the password of the previous
            // iteration, using the formula above 
            if (position >= previousLength)
            {
                position = 2 * (i - 1) - (position - previousLength);
            }
            
            currentLength = previousLength;
        }
        
        return seed[(int)position];
    }
}