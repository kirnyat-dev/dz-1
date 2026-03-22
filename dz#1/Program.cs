namespace dz_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // задание 1
            Console.WriteLine("Введите целые числа");
            Console.Write("Число A: ");
            int A = Convert.ToInt32(Console.ReadLine());
            Console.Write("Число B: ");
            int B = Convert.ToInt32(Console.ReadLine());
            Console.Write("Число C: ");
            int C = Convert.ToInt32(Console.ReadLine());

            if (C > A || C > B)
            {
                Console.WriteLine("Не один квадрат нельзя поместить в прямоугольник!");
                Environment.Exit(0);
            }

            int SquareRec = A * B;
            int SquareSqr = C * C;

            SquareRec -= SquareSqr;
            int AllSquares = 1;
            while (true)
            {
                if (SquareRec >= SquareSqr)
                {
                    SquareRec -= SquareSqr;
                    AllSquares++;
                }
                else
                {
                    Console.WriteLine("Всего квадратов в прямоугольнике размещенно: " + AllSquares);
                    Console.WriteLine("Осталось не занятой площади прямоугольника: " + SquareRec);
                    break;
                }
            }
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();

            // задание 2
            Console.Clear();
            double Contribution = 10000;
            Console.Write("Введите проценты больше 0 и до 25: ");
            double P = Convert.ToDouble(Console.ReadLine());
            if (P < 0 || P > 25)
            {
                Console.WriteLine("Проценты больше или равны 25 или меньше или равны 0!");
                Environment.Exit(0);
            }
            P /= 100.0;

            double S = Contribution;
            int K = 0;
            while (S < 11000)
            {
                S += S * P;
                K++;
            }
            Console.WriteLine("Количество месяцев: " + K);
            Console.WriteLine($"Итоговый вклад: {S:F2}");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();

            // задание 3
            Console.Clear();
            Console.Write("Введите число A: ");
            int Anew = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите число B (должно быть больше A): ");
            int Bnew = Convert.ToInt32(Console.ReadLine());

            if (Anew >= Bnew)
            {
                Console.WriteLine("Число A должно быть меньше числа B!");
                Environment.Exit(0);
            }

            for (int i = Anew; i <= Bnew; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();

            // задание 4
            Console.Clear();
            Console.Write("Введите целое число N (больше 0): ");
            int N = Convert.ToInt32(Console.ReadLine());

            if (N <= 0)
            {
                Console.WriteLine("Число должно быть больше 0!");
                Environment.Exit(0);
            }
            int originalNumber = N;
            int reversedNumber = 0;

            while (N > 0)
            {
                int lastDigit = N % 10;
                reversedNumber = reversedNumber * 10 + lastDigit;
                N = N / 10;
            }
            Console.WriteLine("Число, прочитанное справа налево: " + reversedNumber);
        }
    }
}