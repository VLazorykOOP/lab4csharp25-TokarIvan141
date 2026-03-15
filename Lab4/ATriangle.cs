using System;

namespace Lab4;

public class ATriangle
{
    protected int a;
    protected int b;
    protected int c;

    public ATriangle(int sideA, int sideB, int color)
    {
        a = sideA;
        b = sideB;
        c = color;
    }

    public int this[int index]
    {
        get
        {
            if (index == 0) return a;
            if (index == 1) return b;
            if (index == 2) return c;
            Console.WriteLine("Помилка: Неправильний індекс!");
            return -1;
        }
        set
        {
            if (index == 0) a = value;
            else if (index == 1) b = value;
            else if (index == 2) c = value;
            else Console.WriteLine("Помилка: Неправильний індекс!");
        }
    }

    public static ATriangle operator ++(ATriangle t)
    {
        t.a++;
        t.b++;
        return t;
    }

    public static ATriangle operator --(ATriangle t)
    {
        t.a--;
        t.b--;
        return t;
    }

    public static bool operator true(ATriangle t)
    {
        return t.a > 0 && t.b > 0;
    }

    public static bool operator false(ATriangle t)
    {
        return t.a <= 0 || t.b <= 0;
    }

    public static ATriangle operator +(ATriangle t, int scalar)
    {
        return new ATriangle(t.a + scalar, t.b + scalar, t.c);
    }

    public static implicit operator string(ATriangle t)
    {
        return $"{t.a}, {t.b}, {t.c}";
    }

    public static implicit operator ATriangle(string s)
    {
        try
        {
            string[] parts = s.Split(',');
            return new ATriangle(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]));
        }
        catch
        {
            return new ATriangle(1, 1, 0);
        }
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Трикутник: a={a}, b={b}, color={c}");
    }
}