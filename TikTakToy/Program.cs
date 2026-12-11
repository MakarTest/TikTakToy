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
        int[,] field = new int[3, 3];
        int user = 1;
        int row, col;

        print(field);

        Console.WriteLine();
        
        for (int turn = 0; turn < 9; turn++)
        {
            do
            {
                Console.Write($"Введите номер строки и столбца для хода (нумерация с 1, ход {user})");
                string[] s = Console.ReadLine().Split();
                row = Convert.ToInt32(s[0]) - 1;
                col = Convert.ToInt32(s[1]) - 1;
            }
            while (!move(row, col, field, user));
            print(field);
            user = user == 1 ? 2 : 1;
        }
    }
}