string[] lines = File.ReadAllLines("input.txt");
int startPosition = 50;
int zeroesCount = 0;
foreach(string line in lines)
{
    char direction = line[0];
    int directionCount = GetNumber(line);
    zeroesCount += directionCount / 100;
    directionCount = directionCount % 100;    
    if (direction == 'L')
{
    if (startPosition > 0 && startPosition - directionCount <= 0) zeroesCount++;
    startPosition = (startPosition - directionCount + 100) % 100;
}
else
{
    if (startPosition + directionCount >= 100) zeroesCount++;
    startPosition = (startPosition + directionCount) % 100;
}
    System.Console.WriteLine(zeroesCount);
}
Console.WriteLine(zeroesCount);
int GetNumber(string line)
{
    string numberInString = "";
    for(int i = 1; i < line.Length; i++)
    {
        numberInString += line[i];
    }
    return int.Parse(numberInString);
}