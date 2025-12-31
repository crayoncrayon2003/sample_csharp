using System;

// 基底クラス
class Animal
{
    public int public_var;    // public 変数
    private int private_var;  // private 変数
    protected int protected_var; // protected 変数

    // コンストラクタ
    public Animal(int i)
    {
        private_var = i;
        Console.WriteLine("this is Constructor");
    }

    // デストラクタ（ファイナライザ）
    ~Animal()
    {
        Console.WriteLine("this is Destructor");
    }
}

// 派生クラス
class Poppy : Animal
{
    public Poppy(int i) : base(i) // 基底クラスのコンストラクタ呼び出し
    {
        // private_var = i; // private は派生クラスからアクセス不可
        Console.WriteLine("bow-wow");
    }
}

class Program
{
    static void Main()
    {
        Poppy poppy = new Poppy(0);
    }
}
