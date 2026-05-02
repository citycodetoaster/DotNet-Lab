class Game1A2B
{
    int[] numbers = {   0, 1, 2, 3, 4,
                        5, 6, 7, 8, 9}; 
    int numberLen;
    int ans=0;
    string str0;
    // 建構函式，決定遊戲數字的位數(N):
    public Game1A2B(int N)
    {
        numberLen = N;
        GenNumber(numberLen);
        while (true)
        {
            Console.Write("Your guess (or 0 to exit): ");
            if (int.TryParse(Console.ReadLine(), out int gus))
            {
                if(gus == 0)break;
                if (IsAvailable(gus))
                {
                    int[] ab = new int[2];
                    ab=GetAB(gus,ans);
                    str0 = str0 + $"{(gus < 1000 ? "0" + gus.ToString() : gus.ToString())}" + " => " + $"{ab[0]}A{ab[1]}B\n";
                    Console.WriteLine(str0);
                    if (ab[0] == 4)
                    {
                        Console.WriteLine("You've got the answer!");
                        break;
                    }
                }
                else Console.WriteLine("Try again");
            }
            else Console.WriteLine("Try again");
            Console.WriteLine();
        }
    }

    // 回傳指定長度且符合規則的數字:
    public int GenNumber(int n)
    {
        Shuffle();
        ans = 0;
        for (int i = 0; i < n; i++) { 
            ans=ans*10+numbers[i];
        }
        return ans;
    }

    // 檢視給定的number字串，是不是符合規則的數字字串:
    public bool IsAvailable(int z)
    {
        if(z<0) return false;
        HashSet<int> set = new HashSet<int>();
        for (int i = 0; i < numberLen; i++)
        {
            set.Add(z % 10);
            z = z / 10;
        }
        if(z>0) return false;
        if (set.Count != numberLen)
        {
            Console.WriteLine("重複輸入");
            return false;
        }
        return true;
    }

    // 回傳比較 guess 與 answer 是 幾A幾B 的結果:
    public int[] GetAB(int guess, int answer)
    {
        int[] ab = { 0, 0 };  // ab[0] for a; ab[1] for b.
        ab[0] = checkA(guess, answer);
        ab[1] = checkB(guess, answer) - ab[0];
        return ab;
    }

    // 洗牌的程式，協助生成符合規則的數字:
    public void Shuffle(int[] num=null)
    {
        if (num == null)num=this.numbers;
        Random r = new Random();

        for (int i = 10 - 1; i > 0; i--)
        {
            int z;
            z = r.Next(0, i + 1);
            if (i == z) continue;
            num[i] = num[i] + num[z];
            num[z] = num[i] - num[z];
            num[i] = num[i] - num[z];
        }
    }
    public int checkA(int z, int answer)
    {
        int count = 0;
        for (int i = 0; i < numberLen; i++)
        {
            if (z % 10 == answer % 10)
            {
                count++;
            }
            z /= 10;
            answer /=10;
        }
        return count;
    }
    public int checkB(int z, int answer)
    {
        HashSet<int> set = new HashSet<int>();
        for(int i = 0;i < numberLen; i++)
        {
            set.Add(z % 10);
            set.Add(answer % 10);
            z /= 10;
            answer /= 10;
        }
        return numberLen*2 - set.Count;
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("Game number 1A2B!(4-digits)");
        Console.WriteLine();
        Game1A2B b = new Game1A2B(4);
        
    }
}