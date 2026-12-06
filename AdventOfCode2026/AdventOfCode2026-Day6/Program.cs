namespace AdventOfCode2026_Day6;

class Program
{
    static void Main(string[] args)
    {
        // ==============
        // Day 6 - Part 1
        // ==============

        Dictionary<int, List<int>> graph = new();

        using (StreamReader reader = new StreamReader("input.txt"))
        {
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();

                int[] vertices = line.Split('-', ',').Select(int.Parse).ToArray();

                int vertex = vertices[0];

                // If the light specified in the line is not
                // already in the graph, add it
                if (!graph.ContainsKey(vertex))
                {
                    graph.Add(vertex, new List<int>());
                }

                for (int i = 1; i < vertices.Length; i++)
                {
                    int neighbour = vertices[i];

                    // If the light specified in the list of connected
                    // lights is not already in the graph, add it
                    if (!graph.ContainsKey(neighbour))
                    {
                        graph.Add(neighbour, new List<int>());
                    }

                    graph[vertex].Add(neighbour);
                    graph[neighbour].Add(vertex);
                }
            }
        }
        
        int lowestDistance = int.MaxValue;
        int centre = 0;
        
        foreach (int vertex in graph.Keys)
        {
            // Dictionary mapping the ID of every other light to
            // how far it is from the current vertex 
            Dictionary<int, int> distances = FindShortestDistances(graph, vertex);
            
            // The greatest distance from the current vertex to
            // any other light in the graph
            int distance = distances.Values.Max();

            // The center of the graph will be the vertex that
            // has the lowest maximum distance to any other
            // point in the graph
            if (distance < lowestDistance)
            {
                lowestDistance = distance;
                centre = vertex;
            }
        }
        
        Console.WriteLine(centre);
        
        // ==============
        // Day 6 - Part 2
        // ==============
        
        // First, calculate the shortest distances from each reference light
        // to every other light in the graph
        Dictionary<int, int> distancesFrom1 = FindShortestDistances(graph, 1);
        Dictionary<int, int> distancesFrom2 = FindShortestDistances(graph, 2);
        Dictionary<int, int> distancesFrom3 = FindShortestDistances(graph, 3);

        // Get the distances from each reference light to light 2026
        int d1 = distancesFrom1[2026];
        int d2 = distancesFrom2[2026];
        int d3 = distancesFrom3[2026];

        // Now that we know the distances of the reference points from light 2026,
        // we can assemble 3 simultaneous equations, and solve them to find the
        // position of light 2026. Since we can only move along the square grid
        // lines, Pythagoras' theorem doesn't help us here, so we will use the
        // Manhattan distance instead: d = |x1 - x2| + |y1 - y2|
        
        // |x - 47| + |y - 30| = d1
        // |x - 29| + |y - 59| = d2
        // |x - 56| + |y - 35| = d3
        
        // Find every possible coordinate for light 2026 that satisfies
        // the distances from the three known reference lights
        List<(int x, int y)> candidates = new List<(int x, int y)>();

        // The easiest way to solve the simultaneous equations is to
        // brute-force them with integer solutions
        for (int x = 47 - d1; x <= 47 + d1; x++)
        {
            // Once the x coordinate is known, the first distance
            // equation determines the possible y coordinates
            int remainingVerticalDistance = d1 - Math.Abs(x - 47);

            // Since the absolute value is used, there are two
            // possible solutions for y
            int y1 = 30 + remainingVerticalDistance;
            int y2 = 30 - remainingVerticalDistance;

            // Check whether the first possible y coordinate is a
            // solution to the simultaneous equations
            if (Math.Abs(x - 47) + Math.Abs(y1 - 30) == d1 &&
                Math.Abs(x - 29) + Math.Abs(y1 - 59) == d2 &&
                Math.Abs(x - 56) + Math.Abs(y1 - 35) == d3)
            {
                candidates.Add((x, y1));
            }

            // Check the second possible y coordinate, ignoring it if it is a duplicate
            if (Math.Abs(x - 47) + Math.Abs(y2 - 30) == d1 &&
                Math.Abs(x - 29) + Math.Abs(y2 - 59) == d2 &&
                Math.Abs(x - 56) + Math.Abs(y2 - 35) == d3 &&
                y1 != y2)
            {
                candidates.Add((x, y2));
            }
        }

        // The three reference lights may leave multiple possible coordinates.
        // If so, use another light whose coordinates can be determined
        // unambiguously from the original three reference lights.
        if (candidates.Count > 1)
        {
            foreach (int vertex in graph.Keys)
            {
                // Skip the three existing reference lights and the target
                if (vertex is 1 or 2 or 3 or 2026)
                {
                    continue;
                }

                // Calculate this light's distances from the three references
                int refD1 = distancesFrom1[vertex];
                int refD2 = distancesFrom2[vertex];
                int refD3 = distancesFrom3[vertex];

                // Find the possible coordinates of this light
                List<(int x, int y)> referenceCandidates = new List<(int x, int y)>();

                for (int x = 47 - refD1; x <= 47 + refD1; x++)
                {
                    // As before, the y coordinate can be calculated
                    // from the x coordinate
                    int remainingVerticalDistance = refD1 - Math.Abs(x - 47);

                    // The absolute value in the equation means there
                    // are two solutions
                    int y1 = 30 + remainingVerticalDistance;
                    int y2 = 30 - remainingVerticalDistance;

                    // Check whether the first y coordinate is a valid solution
                    if (Math.Abs(x - 47) + Math.Abs(y1 - 30) == refD1 &&
                        Math.Abs(x - 29) + Math.Abs(y1 - 59) == refD2 &&
                        Math.Abs(x - 56) + Math.Abs(y1 - 35) == refD3)
                    {
                        referenceCandidates.Add((x, y1));
                    }

                    // Checking the second y coordinate, ignoring it if is a duplicate
                    if (Math.Abs(x - 47) + Math.Abs(y2 - 30) == refD1 &&
                        Math.Abs(x - 29) + Math.Abs(y2 - 59) == refD2 &&
                        Math.Abs(x - 56) + Math.Abs(y2 - 35) == refD3 &&
                        y1 != y2)
                    {
                        referenceCandidates.Add((x, y2));
                    }
                }

                // Only use this light if its coordinate is unique
                if (referenceCandidates.Count != 1)
                {
                    continue;
                }

                // We now know the coordinates of this additional reference
                int referenceX = referenceCandidates[0].x;
                int referenceY = referenceCandidates[0].y;

                // Calculate the distance from this reference to light 2026
                Dictionary<int, int> distancesFromReference = FindShortestDistances(graph, vertex);
                int d4 = distancesFromReference[2026];

                // Only keep target coordinates that satisfy the
                // Manhattan distance equation
                candidates = candidates
                    .Where(p =>
                        Math.Abs(p.x - referenceX) +
                        Math.Abs(p.y - referenceY) == d4)
                    .ToList();
                
                // When there is a unique coordinate pair, stop
                if (candidates.Count == 1)
                {
                    break;
                }
            }
        }

        (int x, int y) candidate = candidates[0];
        Console.WriteLine($"{candidate.x},{candidate.y}");
    }

    static Dictionary<int, int> FindShortestDistances(Dictionary<int, List<int>> graph, int start)
    {
        Dictionary<int, int> distances = new Dictionary<int, int>();
        Queue<int> queue = new Queue<int>();

        distances[start] = 0;
        queue.Enqueue(start);

        // Continue searching while there are still neighbors to check
        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            // Search through each vertex neighboring the current vertex
            foreach (int neighbour in graph[current])
            {
                // If the current neighbor has not been checked, add it to
                // the dictionary and add the neighbor to the queue  
                if (!distances.ContainsKey(neighbour))
                {
                    distances[neighbour] = distances[current] + 1;
                    queue.Enqueue(neighbour);
                }
            }
        }

        return distances;
    }
}