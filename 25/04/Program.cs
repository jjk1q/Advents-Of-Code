using System.ComponentModel;
using System.Net;

string[] lines = File.ReadAllLines("test");
int removed = 0;
int rows = lines.Length;
int cols = lines[0].Length;

char[,] field = new char[rows,cols];

for(int y = 0; y < rows; y++)
{
    for(int x = 0; x < cols; x++)
    {
        field[y,x] = lines[y][x];
    }
}
int oldRemoved = 0;
do
{
oldRemoved = removed;
for(int y = 0; y < field.GetLength(0); y++)
{
    for(int x = 0; x < field.GetLength(1); x++)
    {
        if(field[y,x] != '@') continue;
        if(IsValid(field,x,y))
        {
            field[y,x] = 'x';
            removed++;
        }

    }
}
}while(oldRemoved != removed);
System.Console.WriteLine(removed);


bool IsValid(char[,] field, int x, int y)
{
    int count = 0;
        
        
        for(int row = -1; row <= 1 ; row++)
        {
            for(int col = -1; col <= 1; col++)
            {
                if(row == 0 && col == 0) continue;
                int nx = col + x;
                int ny = row + y;

                if(nx < 0 || nx >= field.GetLength(1) || ny < 0 || ny >= field.GetLength(0))
                    continue;
                if(field[ny,nx] == '@')
                    count++;
            }
        }
        if(count < 4) return true;
        return false;
}
