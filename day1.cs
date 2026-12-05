using System.Formats.Asn1;
using System.IO;
using System.Runtime.CompilerServices;

List<int> reads = new List<int>();

using (StreamReader sr = new StreamReader("inputs/D1input.txt"))
{
    while (sr.Peek() >= 0)
    {
        reads.Add(int.Parse(sr.ReadLine()!));
    }
}

var top3 = reads.GroupBy(c => c).OrderByDescending(x => x.Count()).Take(3).Select(y => y.Key).ToList<int>();
var bottom3 = reads.GroupBy(c => c).OrderByDescending(x => x.Count()).TakeLast(3).Select(y => y.Key).ToList<int>();


int Ans1 = top3[0] * top3[1] * top3[2];
int Ans2 = bottom3[0] * bottom3[1] * bottom3[2];

Console.WriteLine($"P1 Answer is {Ans1}\nP2 Answer is {Ans2}");