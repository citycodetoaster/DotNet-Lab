using System;

class HW0910_1
{
    public static void Run()
    {
        string[,] data = {
                {"成婉財", "27", "91", "21", "33", "13"},
                {"翁雅婷", "96", "90", "40", "55", "69"},
                {"袁維茹", "38", "85", "72", "13", "34"},
                {"黃士哲", "81", "40", "24", "93", "79"},
                {"郭珮珊", "72", "33", "32", "83", "73"},
                {"陳儀琬", "78", "55", "22", "41", "62"},
                {"李碧彥", "30", "48", "13", "93", "70"},
                {"梁健玉", "23", "89", "10", "44", "24"},
                {"許雅淑", "90", "11", "33", "27", "67"},
                {"蕭宛新", "29", "64", "64", "90", "43"}
            };
        int n = data.GetLength(0);
        int m = data.GetLength(1);

        int[] index = new int[n];
        for (int i = 0; i < n; i++) index[i] = i;

        Console.Write("請輸入要排序的科目(1~5):");
        if (!int.TryParse(Console.ReadLine(), out int subject) || subject < 1 || subject > 5)
        {
            Console.WriteLine("錯誤，改為1");
            subject = 1;
        }

        Array.Sort(index, (a, b) =>
        {
            int scoreA = int.Parse(data[a, subject]);
            int scoreB = int.Parse(data[b, subject]);
            return scoreB.CompareTo(scoreA);
        });

        Console.WriteLine($"依照第 {subject} 科成績排序 (由大到小)：");

        foreach (int i in index)
        {
            Console.Write("{0,-6}", data[i, 0]);
            for (int j = 1; j < m; j++)
            {
                Console.Write("{0,5}", data[i, j]);
            }
            Console.WriteLine();
        }
    }
}

class HW0910_2
{
    public static void Run()
    {
        for (int i = 1; i < 10; i++)
        {
            for (int ii = 1; ii < 10; ii++)
            {
                if (ii == 1)
                {
                    Console.Write($"{i}x{ii}={i * ii} ");
                }
                else
                {
                    Console.Write($"{i}x{ii}={((i * ii) < 10 ? " " + (i * ii).ToString() : (i * ii).ToString())} ");
                }
            }
            Console.WriteLine();
        }
    }
}

class HW0910_3
{
    public static void Run()
    {
        for (int i = 1; i < 10; i++)
        {
            for (int ii = 1; ii < 10; ii++)
            {
                if (i + ii >= 10)
                {
                    if (i == 9 && ii == 1) { Console.Write($"{i}x{ii}={i * ii} "); continue; }
                    Console.Write($"{i}x{ii}={((i * ii) < 10 ? " " + (i * ii).ToString() : (i * ii).ToString())} ");
                }
                else
                {
                    if (ii == 1)
                    {
                        Console.Write($"{new string(' ', 6)}");
                    }
                    else
                    {
                        Console.Write($"{new string(' ', 7)}");
                    }
                }
            }
            Console.WriteLine();
        }
    }
}
class HW0910_4
{
    public static void Run()
    {
        bool[,] bools = {
            {  true,  true,  true,  true,  true,  true,  true,  true,  true,  true,},
            {  true,  true,  true,  true,  true,  true,  true,  true,  true,  true,},
            {  true,  true,  true, !true, !true, !true, !true, !true, !true,  true,},
            {  true,  true, !true,  true, !true, !true, !true, !true,  true,  true,},
            {  true,  true, !true, !true,  true, !true, !true,  true,  true,  true,},
            {  true,  true,  true,  true,  true,  true,  true,  true,  true,  true,},
            {  true,  true, !true, !true,  true, !true, !true,  true,  true,  true,},
            {  true,  true, !true,  true, !true, !true, !true, !true,  true,  true,},
            {  true,  true,  true, !true, !true, !true, !true, !true, !true,  true,},
            {  true,  true,  true,  true,  true,  true,  true,  true,  true,  true,}
        };
        for (int i = 1; i < 10; i++)
        {
            for (int ii = 1; ii < 10; ii++)
            {
                if (ii == 1)
                {
                    Console.Write($"{i}x{ii}={i * ii} ");
                }
                else if (bools[i, ii])
                {
                    Console.Write($"{i}x{ii}={((i * ii) < 10 ? " " + (i * ii).ToString() : (i * ii).ToString())} ");
                }
                else
                {
                    Console.Write($"{new string(' ', 7)}");
                }
            }
            Console.WriteLine();
        }
    }
}

class HW0910_5
{
    public static void Run()
    {
        Console.WriteLine("終極密碼猜數字遊戲");
        int min = 1, max = 99, ans = new Random().Next(1, 100);
        while (true)
        {
            Console.WriteLine($"請輸入介於 ({min}, {max}) 之間的數字:");
            if (!int.TryParse(Console.ReadLine(), out int subject))
            {
                Console.WriteLine("錯誤，非數字");
                continue;
            }
            if (subject > min && subject < max)
            {
                if (subject > ans) max = subject;
                else if (ans > subject) min = subject;
                else
                {
                    Console.WriteLine("答對了！"); break;
                }
            }
            else continue;
        }
    }
}
class Program
{
    static void Main()
    {
        Console.Write("請選擇題目（1~5）：");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                HW0910_1.Run();
                break;
            case "2":
                HW0910_2.Run();
                break;
            case "3":
                HW0910_3.Run();
                break;
            case "4":
                HW0910_4.Run();
                break;
            case "5":
                HW0910_5.Run();
                break;
            default:
                Console.WriteLine("無效選項");
                break;

        }
    }
}