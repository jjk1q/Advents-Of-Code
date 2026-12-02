using System.Reflection;

string lines = File.ReadAllText("input.txt");

string test = "roygbv";

var c = lines.Trim().ToList();

int position = 0;
int sum = 0;

char best = ' ';
while (c.Count > 0)
{
    int max = 0;
    foreach(char line in c)
    {
        if(Bla(position, line) > max)
        {
            max = check_char(position,line);
            best = line;
        }
    }
    sum += max;
    position = test.IndexOf(best);
    c.Remove(best);

}

System.Console.WriteLine(sum);



int check_char(int from, char to)// Part1
{
    int pos = from;
    int rValue = 0;
    string test = "roygbv";
    while (true)
    {
        pos++;
        if(pos == 6)
        {
            pos = 0;
        }
        rValue++;
        if(test[pos] == to)
        {
            break;
        }
    }
    return rValue;
}
System.Console.WriteLine(sum);