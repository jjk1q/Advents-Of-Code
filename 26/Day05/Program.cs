using System.Text;

string lines = File.ReadAllText("test.txt");

string[] parts = lines.Trim().Split(' ');

var str = "0";

for(int i = 0; i < parts.Length; i++)
{
    parts[i] = parts[i].Trim('[', ']');
}

var seen = new HashSet<long>();
var q = new Queue<long>();
q.Enqueue(0);
seen.Add(0);

while(q.Count > 0)
{
    long value = q.Dequeue();
    foreach(var part in parts)
    {
        long next = long.Parse(Press(value.ToString(), part));
        if (next > 9999) continue;
        if (seen.Add(next)) q.Enqueue(next);
    }
}

long sum = seen.Sum();
System.Console.WriteLine(sum);


static string Press(string value, string part)
{
    if (part.Contains('-'))
    {
        value = value.Replace(part[0], part[3]);
    }
    else if (part.Contains('*'))
    {
        long temp = long.Parse(value);
        int num = int.Parse(part.Trim('*'));
        temp *= num;
        value = temp.ToString();
    }
    else if (part.Contains('/'))
    {
        long temp = long.Parse(value);
        int num = int.Parse(part.Trim('/'));
        temp /= num;
        value = temp.ToString();
    }
    else if (part.Contains("oct"))
    {
        value = Convert.ToString(long.Parse(value), 8);
    }
    else if (part.Contains("bksp"))
    {
        value = value.Length == 1 ? "0" : value[..^1];
    }
    else
    {
        value = value == "0" ? part : value + part;
    }

    return value;
}