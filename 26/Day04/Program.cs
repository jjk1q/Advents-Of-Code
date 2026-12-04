int sum = 0;
string burmalda = "";
//part 1 string[] lines = File read all lines;
string line = string.Concat(File.ReadAllLines("input.txt"));
//part1 foreach(string line in lines) 
    for(int j = 1; j <= line.Length; j++)
    {
        bool t = false;
        int[] nums = new int[j];
        for(int i = 0; i < line.Length; i++)
        {
            int count = i % j;
            if(line[i] == '?') continue;
            if(nums[count] == 0 || nums[count] == line[i]) nums[count] = line[i];
            else
            {
                t = true;
                break;
            }
        }
        if (!t)
        {
            sum = j;
            break;
        }
    }


System.Console.WriteLine(sum);