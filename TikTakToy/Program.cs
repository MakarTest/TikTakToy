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

    static bool move(int row, int col, int[,] m)
    {
        if (m[row, col] == 0)
        {
            m[row, col] = 1;
            return true;
        }
        return false;
    }
    private static void Main(string[] args)
    {
        int[,] field = new int[4, 3];
        print(field);

        Console.WriteLine();
        Console.Write("Введите номер строки и столбца для хода (нумерация с 1)");
        string[] s = Console.ReadLine().Split();
        int row = Convert.ToInt32(s[0]) - 1, col = Convert.ToInt32(s[1]) - 1;
        move(row, col, field);
        print(field);
        Console.Write("Введите номер строки и столбца для хода (нумерация с 1)");
        s = Console.ReadLine().Split();
        row = Convert.ToInt32(s[0]) - 1;
        col = Convert.ToInt32(s[1]) - 1;
        move(row, col, field);
        print(field);
    }
}