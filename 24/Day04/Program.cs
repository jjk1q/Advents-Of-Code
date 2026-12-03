    using System.Reflection.PortableExecutable;

    string[] lines = File.ReadAllLines("input.txt");

    char[][] arr = new char[lines.Length][];

    for(int i = 0; i < lines.Length; i++)
    {
        arr[i] = lines[i].ToCharArray();
    }

    char[][] copy = arr.Select(t => (char[])t.Clone()).ToArray();

    (int x, int y) = FindPosition(arr);



    int sum = 0;
    (int yq, int xq) = FindPosition(arr);
    for(int i = 0; i < arr.Length; i++)
    {
        for(int j = 0; j < arr[i].Length; j++)
        {
            copy = arr.Select(t => (char[])t.Clone()).ToArray();
            if(copy[i][j] == '.')
            {
                copy[i][j] = '#';
            } 
            
            if(IsLoop(copy,yq, xq, 0)) sum++;
        }
    }

    System.Console.WriteLine(sum);

    bool IsLoop(char[][] grid, int startY, int startX, int startDir)
    {
        int py = startY;
        int px = startX;
        int dir = startDir;

        var seen = new HashSet<(int, int, int)>();
        while (true)
        {
            int x = 0;
            int y = 0;
            switch (dir)
            {
                case 0: y = -1;
                break;
                case 1: x = 1;
                break;
                case 2: y = 1;
                break;
                case 3: x = -1;
                break;
            }
            
            if(py + y < 0 || py + y >= grid.Length || px + x >= grid[py + y].Length || px + x < 0)
            {
                return false;
            }
            if(grid[py + y][px + x] == '#')
            {
                dir = (dir + 1) % 4;
            }
            else
            {
                if(!seen.Add((py + y, px + x, dir)))
                {
                    return true;
                }
                py += y;
                px += x;
            }
        }
        
    }
    int MoveGandona(char[][] grid, int yn, int xn, HashSet<(int,int,int)> seen)// 0 - ok, -1 - turned 90 grad, -2 break;
    {
        int x = 0;
        int y = 0;

        (int py, int px) = FindPosition(grid);

        switch (grid[py][px])
        {
            case '<': x = -1;
            break;
            case '>': x = 1;
            break;
            case '^': y = -1;
            break;
            case 'v': y = 1;
            break;
        }
        
        if(py + y < 0 || py + y >= grid.Length || px + x >= grid[py + y].Length || px + x < 0)
        {
            return -2;
        }
        if(grid[py + y][px + x] == '#')
        {
            grid[py][px] = TurnAround(grid[py][px]);
        }
        else
        {
            if(!seen.Add((py + y, px + x, grid[py][px])))
            {
                return -3;
            }
            grid[py + y][px + x] = grid[py][px];
            grid[py][px] = '.';
        }

        return -1;
    }


    (int, int) FindPosition(char[][] arr)
    {
        for(int i = 0; i < arr.Length; i++)
        {
            for(int j = 0; j < arr[i].Length; j++)
            {
                if(arr[i][j] != '.' && arr[i][j] != '#')
                {
                    return (i, j);
                }
            }
        }
        return (0, 0);
    }

    char TurnAround(char c)
    {
        if(c == '<') return '^';
        if(c == '^') return '>';
        if(c == '>') return 'v';
        if(c == 'v') return '<';
        return '0';
    }

    void PrintArr(char[][] arr)
    {
        for(int i = 0; i < arr.Length; i++)
        {
            for(int j = 0; j < arr[i].Length; j++)
            {
                System.Console.Write(arr[i][j]);
            }
            System.Console.WriteLine();
    
        }
    }

    int CountSteps(char[][] arr)
    {
        int returnValue = 1;
        
        for(int i = 0; i < arr.Length; i++)
        {
            for(int j = 0; j < arr[i].Length; j++)
            {
                if(arr[i][j] == 'X') returnValue++;
            }
        }
        return returnValue;
    }