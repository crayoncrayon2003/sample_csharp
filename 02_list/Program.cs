using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // List<int> の例
        List<int> mylistInt = new List<int>();
        mylistInt.Add(0);
        mylistInt.Add(10);
        mylistInt.Add(20);

        // 通常の for ループで表示
        for (int i = 0; i < mylistInt.Count; i++)
        {
            Console.WriteLine(mylistInt[i]);
        }

        // foreach ループで表示
        foreach (var item in mylistInt)
        {
            Console.WriteLine(item);
        }

        // List<string> の例
        List<string> mylistString = new List<string>();
        mylistString.Add("Hello");
        mylistString.Add("World!");

        // for ループで表示
        for (int i = 0; i < mylistString.Count; i++)
        {
            Console.WriteLine(mylistString[i]);
        }

        // foreach ループで表示
        foreach (var str in mylistString)
        {
            Console.WriteLine(str);
        }
    }
}
