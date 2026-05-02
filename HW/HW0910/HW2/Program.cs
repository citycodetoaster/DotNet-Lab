using System;

class HW0917_1
{
    public static void Run()
    {
        int[][] jag = new int[10][];

        for (int i = 0; i < 10; i++)
        {
            jag[i] = new int[i + 1];
        }
        int n = jag.Length;
        int count = 0;
        for (int i = 0; i < n; i++)
        {
            int m = jag[i].Length;
            for (int ii = 0; ii < m; ii++)
            {
                count++;
                Console.Write($"ary({i},{ii})={(count < 10 ? " " + count.ToString() : count.ToString())} ");
            }
            Console.WriteLine();
        }
    }
}

class HW0917_2
{
    public static void Run()
    {
        int[] ints = new int[20];
        Random r = new Random();
        for (int i = 0; i < ints.Length; i++)
        {
            int a = r.Next(0, 100);
            if (ints.Contains(a))   // 檢查陣列是否已有這個值
            {
                i--;
                continue;
            }
            ints[i] = a;
        }
        Console.WriteLine("{ " + string.Join(", ", ints) + " }");
        ints=Ran(ints);
        Console.WriteLine("{ " + string.Join(", ", ints) + " }");
        ints = Ran(ints);
        Console.WriteLine("{ " + string.Join(", ", ints) + " }");
        ints = Ran(ints);
        Console.WriteLine("{ " + string.Join(", ", ints) + " }");
    }
    static int[] Ran(int[] a)
    {
        Random r = new Random();
        for (int i = 19; i > 0; i--)
        {
            int z;
            z= r.Next(0, i+1);
            if(i==z)continue;
            a[i] = a[i] + a[z];
            a[z] = a[i] - a[z];
            a[i] = a[i] - a[z];
        }
        return a;
    }
}

class HW0917_3
{
    public static void Run()
    {
        int[] ints = new int[81];
        for (int i = 0; i < ints.Length; i++)
        {
            ints[i] = i+1;
        }
        ints = Ran(ints);
        for (int i = 0; i < 9; i++) {
            for (int ii = 0; ii < 9; ii++) {
                Console.Write("+----");
            }
            Console.WriteLine("+");
            for (int ii = 0; ii < 9; ii++) {
                Console.Write($"| {(ints[i * 9 + ii] < 10 ? ints[i * 9 + ii].ToString() + " " : ints[i * 9 + ii].ToString())} ");
            }
            Console.WriteLine("|");
        }
        for (int ii = 0; ii < 9; ii++)
        {
            Console.Write("+----");
        }
        Console.WriteLine("+");
    }
    static int[] Ran(int[] a)
    {
        Random r = new Random();
        for (int i = 80; i > 0; i--)
        {
            int z;
            z = r.Next(0, i + 1);
            if (i == z) continue;
            a[i] = a[i] + a[z];
            a[z] = a[i] - a[z];
            a[i] = a[i] - a[z];
        }
        return a;
    }
}
class HW0917_4
{
    public static void Run()
    {
        int[] ints = new int[20];
        Random r = new Random();
        for (int i = 0; i < ints.Length; i++)
        {
            int a = r.Next(0, 100);
            if (ints.Contains(a))   // 檢查陣列是否已有這個值
            {
                i--;
                continue;
            }
            ints[i] = a;
        }
        Console.WriteLine("{ " + string.Join(", ", ints) + " }");
        ints = Ran(ints);
        Console.WriteLine("{ " + string.Join(", ", ints) + " }");
        ints = Ran(ints);
        Console.WriteLine("{ " + string.Join(", ", ints) + " }");
        ints = Ran(ints);
        Console.WriteLine("{ " + string.Join(", ", ints) + " }");
    }
    static int[] Ran(int[] a)
    {
        Random r = new Random();
        for (int i = 19; i > 0; i--)
        {
            int z;
            z = r.Next(0, i + 1);
            if (i == z) continue;
            a[i] = a[i] + a[z];
            a[z] = a[i] - a[z];
            a[i] = a[i] - a[z];
        }
        return a;
    }
}
class Program
{
    static void Main()
    {
        Console.Write("請選擇題目（1~4）：");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                HW0917_1.Run();
                break;
            case "2":
                HW0917_2.Run();
                break;
            case "3":
                HW0917_3.Run();
                break;
            case "4":
                HW0917_4.Run();
                break;
            default:
                Console.WriteLine("無效選項");
                break;

        }
    }
}
