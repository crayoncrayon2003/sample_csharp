using System;
using System.Globalization;

class Program
{
    /// YYYYMMDDhhmmss → DateTime
    static DateTime ParseTime(string s)
    {
        return DateTime.ParseExact(s, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
    }

    /// 現在時刻 → YYYYMMDDhhmmss
    static string NowTimeString()
    {
        return DateTime.Now.ToString("yyyyMMddHHmmss");
    }

    static void Main()
    {
        // ① 現在時刻を取得
        string now = NowTimeString();

        // ② 任意の時刻文字列
        string time1 = "20200320104100";
        string time2 = "20200320094100";

        // ③ 文字列 → DateTime
        DateTime dt1 = ParseTime(time1);
        DateTime dt2 = ParseTime(time2);

        // ④ 時刻差（秒）
        double diff_sec = (dt1 - dt2).TotalSeconds;

        // 出力
        Console.WriteLine($"now      : {now}");
        Console.WriteLine($"time1    : {time1}");
        Console.WriteLine($"time2    : {time2}");
        Console.WriteLine($"diff(sec): {diff_sec}");
    }
}
