string[] lines = File.ReadAllLines("input.txt");
int ans = FindThreeSum(lines);
Console.WriteLine(ans);

int FindThreeSum(string[] lines)
{
    foreach(string line1 in lines)
    {
        int temp1 = int.Parse(line1);
        foreach(string line2 in lines)
        {
            int temp2 = int.Parse(line2);
            foreach(string line3 in lines)
            {
                int temp3 = int.Parse(line3);
                if(temp1+temp2+temp3 == 2020)
                {
                    return temp1*temp2*temp3;
                }
            }
            
        }
    }
    return -1;
}
    


