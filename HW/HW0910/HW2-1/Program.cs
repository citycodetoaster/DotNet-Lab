using System;
class Bingo
{
    static int size;          // 每邊幾個數字，需要是奇數。
    int selected = 0;
    int lines = 0;

    static int[] series, numbers, marks, line;
    Random r = new Random();
    bool playing = true;
    public void play()
    {
        reset();
        while (playing)
        {
            playing = go();
            if (lines >= 5)
            {
                Console.WriteLine("Win");
                break;
            }
        }
    }

    public bool go() {
        show();
        Console.WriteLine($"\ninput a number (1~{size * size}, or 0 to quit): ");
        string inp = Console.ReadLine();
        if (inp.Trim() == "0")
        {
            Console.WriteLine("Quit Bingo game!");
            return false;
        }
        int k = int.Parse(inp);
        if (k < 1 || size * size < k)
        {
            Console.WriteLine("數字超出範圍!");
        }
        else
        {
            int index = Array.IndexOf(numbers,k);
            markCell(index);
        }
        return true;
    }
    public void reset()
    {
        selected = 0;
        lines = 0;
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
        numbers = new int[size * size];
        marks = new int[size * size];
        line = new int[size * 2+2];
        for (int i = 0; i < series.Length; i++)
        {
            series[i] = i + 1;
            numbers[i] = i + 1;
        }
        shuffle();
    }
    public void shuffle()
    {
        numbers = series.ToArray();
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
    public void markCell(int k) {
        if (marks[k] == 0)
        {
            marks[k] = 1;
        }
        else
        {
            Console.WriteLine("選過了");
            return;
        }
        CheckCol(k);
        CheckRow(k);
        CheckLU(k);
        CheckRU(k);
        CheckLine();
    }
    public void CheckRow(int z)
    {
        z = z - z % size;
        if (marks[z] == 0 || line[z / size] == 1) return;

        for (int i = 0; i < size-1; i++) {
            if(marks[z+i] != marks[z+i + 1]) return;
        }
        line[z / size] = 1;
    }
    public void CheckCol(int z)
    {
        z = z % size;
        if (marks[z] == 0 || line[z +size] == 1) return;

        for (int i = 0; i < size-1; i++)
        {
            if (marks[z + i*size] != marks[z + (i + 1)*size]) return;
        }
        line[z + size] = 1;
    }

    public void CheckLU(int z) {
        if (z % (size+1) != 0 || line[size*2]==1) return;
        for(int i=0;i<size-1; i++)
        {
            if (marks[i*(size+1)] != marks[(i+1) * (size + 1)]) return;
        }
        line[size*2] = 1;
    }
    public void CheckRU(int z) {
        if(z==0 || z%(size-1)!=0 || line[size * 2 +1] == 1) return;
        for (int i = 1; i < size ; i++)
        {
            if (marks[i * (size - 1)] != marks[(i + 1) * (size - 1)]) return;
        }
        line[size * 2+1] = 1;
    }
    public void CheckLine() {
        lines=line.Sum();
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
                if(marks[i * size + ii] == 1)
                {
                    Console.Write($"| @  ");
                }
                else
                {
                    Console.Write($"| {(numbers[i * size + ii] < 10 ? numbers[i * size + ii].ToString() + " " : numbers[i * size + ii].ToString())} ");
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
