namespace AdventOfCode2026_Day1;

class Program
{
    static void Main(string[] args)
    {
        // ==============
        // Day 1 - Part 1
        // ==============
        
        int[] values = new int[1000];

        using (StreamReader reader = File.OpenText("input.txt"))
        {
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                values[int.Parse(line)]++;
            }
        }

        // The 3 largest values in the array
        int[] largestValues = new int[3];
        
        // The indices of the 3 largest values in the array
        int[] largestIndices = new int[3];

        for (int i = 0; i < values.Length; i++)
        {
            int current = values[i];

            if (current > largestValues[0])
            {
                // Shift down old values
                largestValues[2] = largestValues[1];
                largestIndices[2] = largestIndices[1];

                largestValues[1] = largestValues[0];
                largestIndices[1] = largestIndices[0];
                
                // Insert new value to first place
                largestValues[0] = current;
                largestIndices[0] = i;
            }
            else if (current > largestValues[1])
            {
                // Shift down old value
                largestValues[2] = largestValues[1];
                largestIndices[2] = largestIndices[1];
                
                // Insert new value to second place
                largestValues[1] = current;
                largestIndices[1] = i;
            }
            else if (current > largestValues[2])
            {
                // Insert new value to third place
                largestValues[2] = current;
                largestIndices[2] = i;
            }
        }
        
        // Finding the product of the 3 values by aggregating with a multiplier function
        Console.WriteLine(largestIndices.Aggregate(1, (x, y) => x * y ));
        
        // ==============
        // Day 1 - Part 2
        // ==============
        
        // The 3 smallest values in the array
        int[] smallestValues = new int[3];
        Array.Copy(largestValues, smallestValues, 3);
        
        // The indices of the 3 smallest values in the array
        int[] smallestIndices = new int[3];
        Array.Copy(largestIndices, smallestIndices, 3);
        
        // These initial contents of these arrays are copied from the largest to
        // ensure that all other values are smaller, and are therefore caught by
        // the if statements in the loop. If the values were not copied over, all
        // the values in the arrays would be 0, and nothing would be less than that,
        // meaning that the actual smallest values would never be found.
        
        for (int i = 0; i < values.Length; i++)
        {
            int current = values[i];

            // Ignoring any values that do not appear at all in the input data
            if (current == 0)
            {
                continue;
            }
            
            if (current < smallestValues[0])
            {
                // Shift down old values
                smallestValues[2] = smallestValues[1];
                smallestIndices[2] = smallestIndices[1];

                smallestValues[1] = smallestValues[0];
                smallestIndices[1] = smallestIndices[0];
                
                // Insert new value to first place
                smallestValues[0] = current;
                smallestIndices[0] = i;
            }
            else if (current < smallestValues[1])
            {
                // Shift down old value
                smallestValues[2] = smallestValues[1];
                smallestIndices[2] = smallestIndices[1];
                
                // Insert new value to second place
                smallestValues[1] = current;
                smallestIndices[1] = i;
            }
            else if (current < smallestValues[2])
            {
                // Insert new value to third place
                smallestValues[2] = current;
                smallestIndices[2] = i;
            }
        }
        
        // Finding the product of the 3 values by aggregating with a multiplier function
        Console.WriteLine(smallestIndices.Aggregate(1, (x, y) => x * y ));
    }
}