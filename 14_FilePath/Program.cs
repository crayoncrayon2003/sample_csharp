using System;
using System.IO;
using System.Reflection;

class Program
{
    static void Main()
    {
        try
        {
            // 実行ファイルのフルパスを取得
            string exePath = Assembly.GetExecutingAssembly().Location;

            // 実行ファイルが存在するディレクトリ
            string exeDir = Path.GetDirectoryName(exePath);

            Console.WriteLine("Executable directory: " + exeDir);

            // 実行ファイルのあるディレクトリを走査
            foreach (var entry in Directory.GetFileSystemEntries(exeDir))
            {
                bool isDir = Directory.Exists(entry);
                string name = Path.GetFileName(entry);
                Console.WriteLine($"{(isDir ? "[DIR ]" : "[FILE]")} {name}");
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine("Error: " + e.Message);
        }
    }
}
