string[] lines = File.ReadAllLines("input.txt");

var visited = new HashSet<(int,int)>();
int santaX = 0;
int santaY = 0;

int roboX = 0;
int roboY = 0;
foreach(string line in lines)
{
    for(int i = 0; i < line.Length; i++)
    {
        if(i % 2 == 0)
        {
            if(line[i] == '^') santaY++;
            else if(line[i] == 'v') santaY--;
            else if(line[i] == '>') santaX++;
            else if(line[i] == '<') santaX--;
        }
        else
        {
            if(line[i] == '^') roboY++;
            else if(line[i] == 'v') roboY--;
            else if(line[i] == '>') roboX++;
            else if(line[i] == '<') roboX--;
        }
        visited.Add((santaX,santaY));
        visited.Add((roboX,roboY));
    }
}   
Console.WriteLine(visited.Count);
