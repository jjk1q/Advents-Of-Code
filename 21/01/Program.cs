using System.Text.Json.Serialization;

string[] lines = File.ReadAllLines("input.txt");

//Part 1 
/*int count = FindIncreases(lines);
Console.WriteLine(count);

int FindIncreases(string[] lines)
{
    int count = 0;
    for(int i = 1; i < lines.Length; i++)
    {
        if(int.Parse(lines[i-1]) < int.Parse(lines[i]))
        {
            count++;
        }

    }
    return count;
}
*/

//Part 2 


int FindIncreases(int[] lines)
{
    int count = 0;
    for(int i = 1; i < lines.Length; i++)
    {
        if(lines[i-1] < lines[i])
        {
            count++;
        }

    }
    return count;
}


int[] ns = IntFindTheSumOfMeasurements(lines);
Console.WriteLine(FindIncreases(ns));
int[] IntFindTheSumOfMeasurements(string[] lines)
{
    int[] ns = new int[lines.Length - 2];
    
    for(int i = 0; i < lines.Length - 2 ; i++)
    {
        int sum = 0;
        for(int j = i; j < i+3; j++)
        {
            sum += int.Parse(lines[j]);
        }
        ns[i] = sum;
    }
    return ns;
}
