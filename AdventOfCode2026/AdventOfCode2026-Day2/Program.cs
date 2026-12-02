namespace AdventOfCode2026_Day2;

class Program
{
    static void Main(string[] args)
    {
        // ==============
        // Day 2 - Part 1
        // ==============

        List<char> program = new List<char>();
        
        using (StreamReader reader = File.OpenText("input.txt"))
        {
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();

                foreach (char c in line)
                {
                    program.Add(c);
                }
            }
        }

        string pattern = "roygbv";
        int distance = 0;
        int currentIndex = 0;
        int nextIndex;

        foreach (char c in program)
        {
            nextIndex = pattern.IndexOf(c);
            
            // If the index of the next waypoint in the program would be behind
            // the robot, use the next waypoint along
            nextIndex = (nextIndex <= currentIndex) ? nextIndex + pattern.Length : nextIndex;
            
            distance += nextIndex - currentIndex;
            
            // Setting the current index back within the bounds of the pattern
            currentIndex = nextIndex % pattern.Length;
        }
        
        Console.WriteLine(distance);
        
        // ==============
        // Day 2 - Part 2
        // ==============

        Dictionary<char, int> instructionOccurrences = new Dictionary<char, int>();
        
        // Each character in the program is mapped to a value indicating the number
        // of times it occurs in the input program 
        foreach (char c in program)
        {
            if (!instructionOccurrences.ContainsKey(c))
            {
                instructionOccurrences[c] = 0;
            }
            
            instructionOccurrences[c]++;
        }

        // Resetting variables for part two
        distance = 0;
        currentIndex = 0;
        
        while (instructionOccurrences.Count > 0)
        {
            // Iterating backwards from the index of the next occurence of the
            // current letter to the current letter
            for (int i = currentIndex + pattern.Length; i > currentIndex; i--)
            {
                nextIndex = i % 6;
                char instruction = pattern[nextIndex];
                
                // If there are no more of the letter to use, ignore this iteration
                if (!instructionOccurrences.ContainsKey(instruction))
                {
                    continue;
                }
            
                // Decrease the number of the letter available to use by one
                instructionOccurrences[instruction]--;

                // If there are no more uses, remove that letter
                if (instructionOccurrences[instruction] == 0)
                {
                    instructionOccurrences.Remove(instruction);
                }
                
                distance += i - currentIndex;
                currentIndex = nextIndex;
                break;
            }
        }

        Console.WriteLine(distance);
    }
}