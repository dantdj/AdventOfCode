// I know there's modulo ways to traverse the string, but I went for loops for simplicity

var fileInput = File.ReadAllText("../../../input.txt").Trim();

Console.WriteLine($"Part One: {PartOne(fileInput)}");
Console.WriteLine($"Part Two: {PartTwo(fileInput)}");

int PartOne(string input)
{
    var waypoints = "roygbv";
    var index = 0;
    var distanceTravelled = 0;
    var answer = 0;

    foreach (var instruction in input)
    {
        while (true)
        {
            if (waypoints[index] == instruction)
            {
                answer += distanceTravelled;
                index = index == waypoints.Length - 1 ? 0 : index + 1;
                distanceTravelled = 1;
                break;
            }
            
            index = index == waypoints.Length - 1 ? 0 : index + 1;
            distanceTravelled++;
        }
    }

    return answer;
}

// I don't really like this answer but it works
int PartTwo(string input)
{
    var answer = 0;

    var startLoc = 0;
    while (input.Length > 0)
    {
        var (bestDistance, bestInstruction, newLoc) = FindBestDistance(input, startLoc);
        startLoc = newLoc;
        answer += bestDistance;

        input = input.Remove(input.IndexOf(bestInstruction), 1);
    }

    return answer;
}

(int, char, int) FindBestDistance(string instructions, int startLoc)
{
    var waypoints = "roygbv";
    
    var distanceTravelled = 0;
    var bestDistance = 0;
    var bestInstruction = '.';
    var indexAfterBestInstruction = 0;

    foreach (var instruction in instructions)
    {
        var index = startLoc;
        while (true)
        {
            index = index == waypoints.Length - 1 ? 0 : index + 1;
            distanceTravelled++;

            if (waypoints[index] == instruction)
            {
                if (distanceTravelled > bestDistance)
                {
                    bestDistance = distanceTravelled;
                    bestInstruction = instruction;
                    indexAfterBestInstruction = index;
                }
                distanceTravelled = 0;

                break;
            }
        }
    }
    
    return (bestDistance, bestInstruction, indexAfterBestInstruction);
}