using System;

class Poppy
{
    public int public_var;   // public 変数
    private int private_var; // private 変数
    protected int protected_var; // protected 変数

    // コンストラクタ
    public Poppy(int i)
    {
        private_var = i;
        Console.WriteLine("this is Constructor");
    }

    // デストラクタ（C# はファイナライザとして記述）
    ~Poppy()
    {
        Console.WriteLine("this is Destructor");
    }
}

class Kitty
{
    public int public_var;   // public 変数
    private int private_var; // private 変数
    protected int protected_var; // protected 変数

    // コンストラクタ
    public Kitty(int i)
    {
        private_var = i;
        Console.WriteLine("this is Constructor");
    }

    // デストラクタ（C# ではファイナライザ）
    ~Kitty()
    {
        Console.WriteLine("this is Destructor");
    }
}

class Program
{
    static void Main()
    {
        Kitty kitty = new Kitty(0);
        kitty.public_var++;

        Poppy poppy = new Poppy(0);
        poppy.public_var++;
    }
}
