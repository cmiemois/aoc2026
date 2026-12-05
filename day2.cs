using System.Text;

int[][] matrix = [
    [6,1,2,3,4,5], //curr R to next ROYGBV
    [5,6,1,2,3,4], //curr O
    [4,5,6,1,2,3], //curr Y
    [3,4,5,6,1,2], //curr G
    [2,3,4,5,6,1], //curr B
    [1,2,3,4,5,6]  //curr V
];

int currentPosition = 0;
int nextPosition = 0;
int distance = 0;
string str = "roygbv";
using (StreamReader sr = new StreamReader("inputs/D2input.txt"))
{
    while(sr.Peek() >= 0)
    {
        int read = sr.Read();
        if(read == -1)
        {
            break;
        }
        nextPosition = str.IndexOf((char)read);
        distance += matrix[currentPosition][nextPosition];
        currentPosition = nextPosition;
        Console.WriteLine($"Distance so far: {distance}");
    }
}

Console.WriteLine($"Answer is {distance}");
