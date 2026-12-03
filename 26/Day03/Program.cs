using System.Xml;

string[] lines = File.ReadAllLines("input.txt");

List<(int, int)> trees = new List<(int, int)>();

for(int i = 0; i < lines.Length; i++)
{
    for(int j = 0; j < lines[i].Length; j++)
    {
        if(lines[i][j] == '#')
        {
            trees.Add((i,j));
        }
    }
}

int sum = 0;

for(int i = 0; i < trees.Count(); i++)
{
    for(int j = 0; j < trees.Count(); j++)
    {
        if(j == i) continue;
        
        (int a1, int a2) = trees[i];
        (int b1, int b2) = trees[j];

        int a = b1 - a1;
        int b = b2 - a2;

        int c1 = b1 + b;
        int c2 = b2 - a;

        int d1 = a1 + b;
        int d2 = a2 - a;

        if(c1 < lines.Length && c1 >= 0 && c2 < lines[0].Length && c2 >= 0 && d1 < lines.Length && d1 >= 0 && d2 < lines[0].Length && d2 >= 0)
        {
            if(lines[c1][c2] == '#' && lines[d1][d2] == '#')
            {
                sum++;
            }
        }
    }
}




System.Console.WriteLine(sum / 4);

