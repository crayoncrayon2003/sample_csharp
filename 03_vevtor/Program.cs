using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Vector<int> に相当する List<int>
        List<int> myVectorInt = new List<int>();
        myVectorInt.Add(0);
        myVectorInt.Add(10);
        myVectorInt.Add(20);

        // for ループで表示
        for (int i = 0; i < myVectorInt.Count; i++)
        {
            Console.WriteLine(myVectorInt[i]);
        }

        // foreach ループで表示
        foreach (var value in myVectorInt)
        {
            Console.WriteLine(value);
        }

        // Vector<pair<string, string>> に相当する List<(string, string)>
        List<(string, string)> myVectorString = new List<(string, string)>();
        myVectorString.Add(("a", "x"));
        myVectorString.Add(("b", "y"));
        myVectorString.Add(("c", "z"));

        // for ループで表示
        for (int i = 0; i < myVectorString.Count; i++)
        {
            var pair = myVectorString[i];
            Console.WriteLine($"{pair.Item1}, {pair.Item2}");
        }

        // foreach ループで表示
        foreach (var pair in myVectorString)
        {
            Console.WriteLine($"{pair.Item1}, {pair.Item2}");
        }
    }
}
