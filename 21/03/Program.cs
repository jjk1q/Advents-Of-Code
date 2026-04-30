const int LENGTH = 12;

string[] lines = File.ReadAllLines("input.txt");
//part 1
/*(int[] zeroes, int[] ones) = GetAmountOfZeroesAndOnes(lines);
(string gammaRate, string epsilonRate) = GetRates(zeroes, ones);
long result = ConvertBinaryToDecimal(gammaRate) * ConvertBinaryToDecimal(epsilonRate);
Console.WriteLine(result);*/

(int[], int[]) GetAmountOfZeroesAndOnes(string[] lines)
{
    int[] zeroes = new int[LENGTH];
    int[] ones = new int[LENGTH];
    foreach(string line in lines)
    {
        for(int i =0; i < line.Length; i++)
        {
            if(line[i] == '0')
            {
                zeroes[i]++;
            }
            else
            {
                ones[i]++;
            }
        }
    }
    return(zeroes,ones);
}

(string, string) GetRates(int[] zeroes, int[] ones)
{
    string gammaRate = "";
    string epsilonRate = "";
    for(int i = 0; i < LENGTH; i++)
    {
        if(zeroes[i] > ones[i])
        {
            gammaRate += 0;
            epsilonRate += 1;
        }
        else
        {
            gammaRate += 1;
            epsilonRate += 0; 
        }
    }
    return (gammaRate, epsilonRate);
}

long ConvertBinaryToDecimal(string s)
{
    long t = long.Parse(s);
    int count = 0;
    long returnValue = 0;
    while(t > 0)
    {
        returnValue += t % 10 * (long)Math.Pow(2,count);
        t /= 10;
        count++;
    }
    return returnValue;
}

//part 2 

string oxygen = FindRates(lines, true);
string co2 = FindRates(lines, false);
long result = ConvertBinaryToDecimal(oxygen) * ConvertBinaryToDecimal(co2);
Console.WriteLine(result);


string FindRates(string[] lines, bool oxygen)
{
    List<string> remaining = new List<string>(lines);
    for(int i = 0; i < LENGTH; i++)
    {
        if(remaining.Count == 1) return remaining[0];
        int zeroes = 0;
        int ones = 0;
        foreach(string number in remaining)
        {
            if(number[i] == '0') zeroes ++;
            else ones++;
        }
        if(oxygen)
        {
            if(ones >= zeroes)
            {
                List<string> newRemaining = new List<string>();
                foreach(string number in remaining)
                {
                    if(number[i] == '1') newRemaining.Add(number);
                }
                remaining = newRemaining;
            }
            else
            {
                List<string> newRemaining = new List<string>();
                foreach(string number in remaining)
                {
                    if(number[i] == '0') newRemaining.Add(number);
                }
                remaining = newRemaining;
            }
        }
        else
        {
            if(zeroes<= ones)
            {
                List<string> newRemaining = new List<string>();
                foreach(string number in remaining)
                {
                    if(number[i] == '0') newRemaining.Add(number);
                }
                remaining = newRemaining;
            }
            else
            {
                List<string> newRemaining = new List<string>();
                foreach(string number in remaining)
                {
                    if(number[i] == '1') newRemaining.Add(number);
                }
                remaining = newRemaining;
            }
        }
        

    }
    
    return remaining[0];
}