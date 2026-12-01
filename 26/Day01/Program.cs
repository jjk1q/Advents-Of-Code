string[] lines = File.ReadAllLines("input.txt");

var counts = new Dictionary<int, int>();

for(int i = 0; i < lines.Count(); i++)
{
    if (counts.ContainsKey(int.Parse(lines[i])))
    {
        counts[int.Parse(lines[i])]++;
    }
    else
    {
        counts.Add(int.Parse(lines[i]), 1);
    }
}


long sum = 1;
int count = 0;
foreach(var (key, value) in counts.OrderBy(p => p.Value))
{
    if (count++ == 3) break;
    sum *= key;
}

Console.WriteLine(sum);

