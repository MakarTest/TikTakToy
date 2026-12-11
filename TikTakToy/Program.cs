internal class Program
{
    static void print(int[,] m)
    {
        for (int row = 0; row < m.GetLength(0); row++)
        {
            for (int col = 0; col < m.GetLength(1); col++)
                Console.Write(m[row, col]);
            Console.WriteLine();
        }
    }

    static bool move(int row, int col, int[,] m, int user)
    {
        if (m[row, col] == 0)
        {
            m[row, col] = user;
            return true;
        }
        return false;
    }

    // 1 - крестик, 2 - нолик
    private static void Main(string[] args)
    {
        int[,] field = new int[4, 3];
        int user = 1;
        print(field);

        Console.WriteLine();
        Console.Write("Введите номер строки и столбца для хода (нумерация с 1)");
        string[] s = Console.ReadLine().Split();
        int row = Convert.ToInt32(s[0]) - 1, col = Convert.ToInt32(s[1]) - 1;
        if (move(row, col, field, user))
        {
            print(field);
            Console.Write("Введите номер строки и столбца для хода (нумерация с 1)");
            s = Console.ReadLine().Split();
            row = Convert.ToInt32(s[0]) - 1;
            col = Convert.ToInt32(s[1]) - 1;
            //if (user == 1)
            //    user = 2;
            //else 
            //    user = 1;
            user = user == 1 ? 2 : 1;

                move(row, col, field, user);
            print(field);
        }
    }
}