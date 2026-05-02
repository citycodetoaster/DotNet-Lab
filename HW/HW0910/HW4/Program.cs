using System;
using System.Drawing;
using System.Security.Cryptography;

class Row_Col
{
    int[] numbers = {   0, 1, 2, 3, 4,
                        5, 6, 7, 8, 9};
    public void Ran()
    {
        Random r = new Random();

        for (int i = 10 - 1; i > 0; i--)
        {
            int z;
            z = r.Next(0, i + 1);
            if (i == z) continue;
            numbers[i] = numbers[i] + numbers[z];
            numbers[z] = numbers[i] - numbers[z];
            numbers[i] = numbers[i] - numbers[z];
        }
    }
    public void Gus()
    {
        Ran();
        while (true) {
            if (int.TryParse(Console.ReadLine(), out int z))
            {
                if (z == -1)
                {
                    break;
                }
                if (checkself(z))
                {
                    int A, B;
                    A=checkA(z);
                    B=checkB(z)-A;
                    Console.WriteLine($"{A}A{B}B");
                    if (A == 4) {
                        Console.WriteLine("Win");
                        break;
                    }
                }
            }
            else
            {
                Console.WriteLine("錯誤輸入");
            }
        }
    }
    public bool checkself(int z)
    {
        int a1=z/1000, a2=z/100%10, a3=z/10%10, a4=z%10;
        HashSet<int> set = new HashSet<int>();
        set.Add(a1);
        set.Add(a2);
        set.Add(a3);
        set.Add(a4);
        if(set.Count!=4){
            Console.WriteLine("重複輸入");
            return false;
        }
        return true;
    }
    public int checkA(int z)
    {
        int a1 = z / 1000, a2 = z / 100 % 10, a3 = z / 10 % 10, a4 = z % 10;
        int count = 0;
        if (a1 == numbers[0])
        {
            count++;
        }
        if (a2 == numbers[1]) {
            count++;
        }
        if (a3 == numbers[2]) {
            count++;
        }
        if (a4 == numbers[3]) {
            count++;
        }
        return count;
    }
    public int checkB(int z) {
        int a1 = z / 1000, a2 = z / 100 % 10, a3 = z / 10 % 10, a4 = z % 10;
        HashSet<int> set = new HashSet<int>();
        set.Add(a1);
        set.Add(a2);
        set.Add(a3);
        set.Add(a4);
        set.Add(numbers[0]);
        set.Add(numbers[1]);
        set.Add(numbers[2]);
        set.Add(numbers[3]);
        return 8-set.Count;
    }
}
class Program
{
    static void Main()
    {
        Row_Col b= new Row_Col();
        b.Gus();
    }
}