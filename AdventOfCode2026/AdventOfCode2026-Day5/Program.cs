namespace AdventOfCode2026_Day5;

class Program
{
    static void Main(string[] args)
    {
        // ==============
        // Day 5 - Part 1
        // ==============

        List<string> buttons = new List<string>();

        using (StreamReader reader = File.OpenText("input.txt"))
        {
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                line = line.Replace("[", "").Replace("]", "");
                buttons.AddRange(line.Split(' ').ToList());
            }
        }

        bool[] seen = new bool[1000];
        int totalTime = 0;

        foreach (var firstPress in buttons)
        {
            // Calculating the result of pressing the button a single time
            int firstPressValue = EvaluateButtonPress(firstPress, 0);
            int currentTime = firstPressValue;
            
            if (!seen[currentTime])
            {
                seen[currentTime] = true;
                totalTime += currentTime;
            }
            
            foreach (var secondPress in buttons)
            {
                // Using the result of pressing the first button, calculate the
                // result of pressing a second button
                int secondPressValue = EvaluateButtonPress(secondPress, firstPressValue);
                currentTime = secondPressValue;
                
                if (!seen[currentTime])
                {
                    seen[currentTime] = true;
                    totalTime += currentTime;
                }
                
                foreach (var thirdPress in buttons)
                {
                    // Using the result of pressing the second button, calculate
                    // the result of pressing a third button
                    int thirdPressValue = EvaluateButtonPress(thirdPress, secondPressValue);
                    currentTime = thirdPressValue;
                    
                    if (!seen[currentTime])
                    {
                        seen[currentTime] = true;
                        totalTime += currentTime;
                    }
                }
            }
        }

        Console.WriteLine(totalTime);
        
        // ==============
        // Day 5 - Part 2
        // ==============
        
        seen = new bool[10000];
        totalTime = SumReachableTimes(0, buttons, seen);

        Console.WriteLine(totalTime);
    }

    static int EvaluateButtonPress(string button, int currentTime)
    {
        // If the button is a number
        if (int.TryParse(button, out _))
        {
            int newTime = int.Parse(currentTime + button);
            return newTime;
        }

        int value;
        switch (button)
        {
            // If the button is the multiply button
            case string when button.Contains('*'):
                value = int.Parse(button[1..]);
                return currentTime * value;
            
            // If the button is the divide button
            case string when button.Contains('/'):
                value = int.Parse(button[1..]);
                return currentTime / value;
            
            // If the button is the replace button
            case string when button.Contains("->"):
                char from = button[0];
                char to = button[3];
                value = int.Parse(currentTime.ToString().Replace(from, to));
                return value;
            
            // If the button is the octal button
            case "oct":
                return int.Parse(Convert.ToString(currentTime, 8));
            
            // If the button is the backspace button
            case "bksp":
                string num = currentTime.ToString();
                return int.Parse(num.Length > 1 ? num[..^1] : "0");
            
            default:
                return 0;
        }
    }

    static int SumReachableTimes(int currentTime, List<string> buttons, bool[] seen)
    {
        int totalTime = 0;
        
        foreach (string button in buttons)
        {
            // Find the result of pressing the button
            int newTime = EvaluateButtonPress(button, currentTime);
            
            // Ignoring any times that are greater than 4 digits,
            // or have been seen already
            if (newTime > 9999 || seen[newTime])
            {
                continue;
            }
            
            seen[newTime] = true;
            totalTime += newTime + SumReachableTimes(newTime, buttons, seen);
        }
        
        return totalTime;
    }
}