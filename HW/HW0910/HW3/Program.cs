using System;
class Bingo
{
    static int size;          // 每邊幾個數字，需要是奇數。
    int lines1 = 0;
    int lines2 = 0;

    static int[] series, numbers1, numbers2, marks1, marks2, line1, line2;
    Random r = new Random();
    bool playing = true, turn = true, turn2 = true;
    public void play()
    {
        reset();
        show();
        while (playing)
        {
            playing = go();
            if (lines1 >= 5&& lines2 >= 5)
            {
                Console.WriteLine("平手");
                break;
            }
            else if (lines1 >= 5)
            {
                Console.WriteLine("Win");
                break;
            }
            else if (lines2 >= 5)
            {
                Console.WriteLine("Lose");
                break;
            }
        }
    }

    public bool go()
    {
        int k;
        if (turn)
        {
            turn = !turn;
            Console.WriteLine($"\ninput a number (1~{size * size}, or 0 to quit): ");
            string inp = Console.ReadLine();
            if (inp.Trim() == "0")
            {
                Console.WriteLine("Quit Bingo game!");
                return false;
            }
            k = int.Parse(inp);
        }
        else
        {
            turn = !turn;
            k = r.Next(size*size)+1;
        }
        
        if (k < 1 || size * size < k)
        {
            turn = !turn;
            Console.WriteLine("數字超出範圍!");
        }
        else
        {
            int index1 = Array.IndexOf(numbers1, k);
            markCell(1, index1);
            int index2 = Array.IndexOf(numbers2, k);
            markCell(2, index2);   
        }
        if (turn2)
        { 
            Console.WriteLine($"I choose {k}");
            show();
        }
        else
        {
            turn2 = true;
        }
        return true;
    }
    public void reset()
    {
        lines1 = 0;
        lines2 = 0;
        size = 5;
        Console.WriteLine("幾x幾的Bingo，請輸入奇數:");
        string num = Console.ReadLine();
        if (int.TryParse(num, out size) && size % 2 == 1 && size > 0)
        {
        }
        else
        {
            Console.WriteLine("error, default:5");
            size = 5;
        }

        series = new int[size * size];
        numbers1 = new int[size * size];
        marks1 = new int[size * size];
        line1 = new int[size * 2 + 2];
        numbers2 = new int[size * size];
        marks2 = new int[size * size];
        line2 = new int[size * 2 + 2];
        for (int i = 0; i < series.Length; i++)
        {
            series[i] = i + 1;
            numbers1[i] = i + 1;
            numbers2[i] = i + 1;
        }
        shuffle(numbers1);
        shuffle(numbers2);
    }
    public void shuffle(int[] numbers)
    {
        for (int i = size * size - 1; i > 0; i--)
        {
            int z;
            z = r.Next(0, i + 1);
            if (i == z) continue;
            numbers[i] = numbers[i] + numbers[z];
            numbers[z] = numbers[i] - numbers[z];
            numbers[i] = numbers[i] - numbers[z];
        }
    }
    public void markCell(int z, int k)
    {
        int[] marks;
        switch (z)
        {
            case 1:
                marks = marks1;
                break;
            case 2:
                marks = marks2;
                break;
            default:
                marks = marks1;
                break ;
        }
            
        if (marks[k] == 0)
        {
            marks[k] = 1;
        }
        else
        {
            if (turn2)
            {
                turn2 = false;
                turn = !turn;
                Console.WriteLine("選過了");
            }
            return;
        }
        CheckCol(z, k);
        CheckRow(z, k);
        CheckLU(z, k);
        CheckRU(z, k);
        CheckLine(z);
    }
    public void CheckRow(int x, int z)
    {
        int[] marks; int[] line;
        switch (x)
        {
            case 1:
                marks = marks1;
                line = line1;
                break;
            case 2:
                marks = marks2;
                line = line2;
                break;
            default:
                marks = marks1;
                line = line1;
                break;
        }
        z = z - z % size;
        if (marks[z] == 0 || line[z / size] == 1) return;

        for (int i = 0; i < size - 1; i++)
        {
            if (marks[z + i] != marks[z + i + 1]) return;
        }
        line[z / size] = 1;
    }
    public void CheckCol(int x, int z)
    {
        int[] marks; int[] line;
        switch (x)
        {
            case 1:
                marks = marks1;
                line = line1;
                break;
            case 2:
                marks = marks2;
                line = line2;
                break;
            default:
                marks = marks1;
                line = line1;
                break;
        }
        z = z % size;
        if (marks[z] == 0 || line[z + size] == 1) return;

        for (int i = 0; i < size - 1; i++)
        {
            if (marks[z + i * size] != marks[z + (i + 1) * size]) return;
        }
        line[z + size] = 1;
    }

    public void CheckLU(int x, int z)
    {
        int[] marks; int[] line;
        switch (x)
        {
            case 1:
                marks = marks1;
                line = line1;
                break;
            case 2:
                marks = marks2;
                line = line2;
                break;
            default:
                marks = marks1;
                line = line1;
                break;
        }
        if (z % (size + 1) != 0 || line[size * 2] == 1) return;
        for (int i = 0; i < size - 1; i++)
        {
            if (marks[i * (size + 1)] != marks[(i + 1) * (size + 1)]) return;
        }
        line[size * 2] = 1;
    }
    public void CheckRU(int x, int z)
    {
        int[] marks; int[] line;
        switch (x)
        {
            case 1:
                marks = marks1;
                line = line1;
                break;
            case 2:
                marks = marks2;
                line = line2;
                break;
            default:
                marks = marks1;
                line = line1;
                break;
        }
        if (z == 0 || z % (size - 1) != 0 || line[size * 2 + 1] == 1) return;
        for (int i = 1; i < size; i++)
        {
            if (marks[i * (size - 1)] != marks[(i + 1) * (size - 1)]) return;
        }
        line[size * 2 + 1] = 1;
    }
    public void CheckLine(int x)
    {
        switch (x){
            case 1:
                lines1 = line1.Sum(); break;
            case 2:
                lines2 = line2.Sum(); break;
        }
    }

    public void show()
    {
        for (int i = 0; i < size; i++)
        {
            for (int ii = 0; ii < size; ii++)
            {
                Console.Write("+----");
            }
            Console.WriteLine("+");
            for (int ii = 0; ii < size; ii++)
            {
                if (marks1[i * size + ii] == 1)
                {
                    Console.Write($"| @  ");
                }
                else
                {
                    Console.Write($"| {(numbers1[i * size + ii] < 10 ? numbers1[i * size + ii].ToString() + " " : numbers1[i * size + ii].ToString())} ");
                }
            }
            Console.WriteLine("|");
        }
        for (int ii = 0; ii < size; ii++)
        {
            Console.Write("+----");
        }
        Console.WriteLine("+");

        Console.WriteLine();

        for (int i = 0; i < size; i++)
        {
            for (int ii = 0; ii < size; ii++)
            {
                Console.Write("+----");
            }
            Console.WriteLine("+");
            for (int ii = 0; ii < size; ii++)
            {
                if (marks2[i * size + ii] == 1)
                {
                    Console.Write($"| @  ");
                }
                else
                {
                    Console.Write($"| {(numbers2[i * size + ii] < 10 ? numbers2[i * size + ii].ToString() + " " : numbers2[i * size + ii].ToString())} ");
                }
            }
            Console.WriteLine("|");
        }
        for (int ii = 0; ii < size; ii++)
        {
            Console.Write("+----");
        }
        Console.WriteLine("+");
    }

}
class Program
{
    static void Main()
    {
        Bingo b = new Bingo();
        b.play();
    }
}