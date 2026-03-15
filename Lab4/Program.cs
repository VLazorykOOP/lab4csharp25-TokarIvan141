using Lab4;
using System.Text;

namespace Lab4;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("\n=== Меню ===");
            Console.WriteLine("1. Тестування Трикутника (ATriangle)");
            Console.WriteLine("2. Тестування Вектора (VectorDouble)");
            Console.WriteLine("3. Тестування Матриці (MatrixDouble)");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    RunTriangleTask();
                    break;
                case "2":
                    RunVectorTask();
                    break;
                case "3":
                    RunMatrixTask();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невірний вибір");
                    break;
            }
        }
    }

    static void RunTriangleTask()
    {
        Console.WriteLine("\n=== Тест Трикутника ===");
        ATriangle t1 = new ATriangle(3, 4, 10);
        t1.PrintInfo();

        Console.WriteLine("Виконуємо t1++");
        t1++;
        t1.PrintInfo();

        Console.WriteLine($"Індексатор [0] (поле a): {t1[0]}");

        string s = t1;
        Console.WriteLine($"Неявне перетворення в string: {s}");
    }

    static void RunVectorTask()
    {
        Console.WriteLine("\n=== Тест Вектора ===");
        VectorDouble v1 = new VectorDouble(3, 10.5);
        VectorDouble v2 = new VectorDouble(2, 5.0);

        Console.Write("Вектор v1 (3 ел.): "); 
        v1.Display();
        Console.Write("Вектор v2 (2 ел.): "); 
        v2.Display();

        VectorDouble sum = v1 + v2;
        Console.Write("v1 + v2 (за спільними індексами): "); 
        sum.Display();

        VectorDouble scalarSum = v1 + 10.0;
        Console.Write("v1 + 10.0 (скаляр): "); 
        scalarSum.Display();

        Console.WriteLine($"v1 > v2: {v1 > v2}");
        Console.WriteLine($"v1 == v2: {v1 == v2}");

        Console.WriteLine("Перевірка помилки індексатора (v1[5])");
        double val = v1[5];
        Console.WriteLine($"Значення: {val}, Код помилки: {v1.ErrorCode}");
    }

    static void RunMatrixTask()
    {
        Console.WriteLine("\n=== Тест Матриці ===");
        MatrixDouble m1 = new MatrixDouble(2, 2, 5.0);
        MatrixDouble m2 = new MatrixDouble(2, 2, 2.0);

        Console.WriteLine("Матриця M1:");
        m1.Display();

        Console.WriteLine("Матриця M2:");
        m2.Display();

        MatrixDouble mSum = m1 + m2;
        Console.WriteLine("M1 + M2:");
        mSum.Display();

        Console.WriteLine("Множення M1 на вектор [1, 2]:");
        VectorDouble vec = new VectorDouble(2);
        vec[0] = 1; vec[1] = 2;
        VectorDouble resVec = m1 * vec;
        resVec.Display();

        Console.WriteLine($"M1 > M2: {m1 > m2}");

        Console.WriteLine("Індексатор за одним індексом k=2 (m1[2]):");
        Console.WriteLine(m1[2]);
     
    }
}