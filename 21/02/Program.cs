string[] lines = File.ReadAllLines("input.txt");
int[] directions = new int[2];//0 - forward 1 - up/down
int aim = 0;
foreach(string line in lines)
{
    (string direction, int value) = GetDirectionAndValue(line);

    switch (direction)
    {
        case "forward":
            directions[0] += value;
            directions[1] += aim * value;
            break;
        case "down": aim += value; break;
        case "up":   aim -= value; break;
    }

}
Console.WriteLine(directions[0] + " " + directions[1]);
int answer = directions[0] * directions[1];
Console.WriteLine(answer);


(string, int) GetDirectionAndValue(string line)
{
    string s = "";
    string n = "";
    foreach(char c in line)
    {
        if(c >= 'a' && c <= 'z')
            s += c;
        else  if(c >= '0' && c <= '9')
            n += c;
    }

    return (s,int.Parse(n));
}

