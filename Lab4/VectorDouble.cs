using System;

namespace Lab4;

public class VectorDouble
{
    protected double[] FArray;
    protected uint size;
    protected int codeError;
    protected static uint num_vd = 0;

    public VectorDouble()
    {
        size = 1;
        FArray = new double[1] { 0 };
        num_vd++;
    }

    public VectorDouble(uint size)
    {
        this.size = size;
        FArray = new double[size];
        for (uint i = 0; i < size; i++)
            FArray[i] = 0;
        num_vd++;
    }

    public VectorDouble(uint size, double initValue)
    {
        this.size = size;
        FArray = new double[size];
        for (uint i = 0; i < size; i++)
            FArray[i] = initValue;
        num_vd++;
    }

    ~VectorDouble()
    {
        Console.WriteLine("Вектор видалено");
    }

    public void Input()
    {
        for (uint i = 0; i < size; i++)
        {
            Console.Write($"[{i}]: ");
            double.TryParse(Console.ReadLine(), out FArray[i]);
        }
    }

    public void Display()
    {
        for (uint i = 0; i < size; i++)
            Console.Write(FArray[i] + " ");
        Console.WriteLine();
    }

    public void SetValues(double val)
    {
        for (uint i = 0; i < size; i++)
            FArray[i] = val;
    }

    public static uint CountVectors() => num_vd;
    public uint Size => size;
    public int ErrorCode { get => codeError; set => codeError = value; }

    public double this[uint index]
    {
        get
        {
            if (index >= size)
            {
                codeError = -1;
                return 0;
            }
            return FArray[index];
        }
        set
        {
            if (index >= size)
                codeError = -1;
            else
                FArray[index] = value;
        }
    }

    public static VectorDouble operator ++(VectorDouble v)
    {
        for (uint i = 0; i < v.size; i++)
            v.FArray[i]++;
        return v;
    }

    public static VectorDouble operator --(VectorDouble v)
    {
        for (uint i = 0; i < v.size; i++)
            v.FArray[i]--;
        return v;
    }

    public static bool operator true(VectorDouble v)
    {
        if (v.size == 0) return false;
        foreach (var x in v.FArray)
            if (x == 0) return false;
        return true;
    }

    public static bool operator false(VectorDouble v)
    {
        if (v.size == 0) return true;
        foreach (var x in v.FArray)
            if (x == 0) return true;
        return false;
    }

    public static bool operator !(VectorDouble v) => v.size != 0;

    public static VectorDouble operator ~(VectorDouble v)
    {
        VectorDouble res = new VectorDouble(v.size);
        for (uint i = 0; i < v.size; i++)
            res[i] = (int)v.FArray[i];
        return res;
    }

    private static VectorDouble GetBase(VectorDouble v1, VectorDouble v2) => v1.size >= v2.size ? new VectorDouble(v1.size) : new VectorDouble(v2.size);

    public static VectorDouble operator +(VectorDouble v1, VectorDouble v2)
    {
        uint max = Math.Max(v1.size, v2.size);
        uint min = Math.Min(v1.size, v2.size);
        VectorDouble res = new VectorDouble(max);

        for (uint i = 0; i < min; i++)
            res[i] = v1[i] + v2[i];

        for (uint i = min; i < max; i++)
            res[i] = v1.size > v2.size ? v1[i] : v2[i];

        return res;
    }
    public static VectorDouble operator +(VectorDouble v, double s)
    {
        VectorDouble res = new VectorDouble(v.size);
        for (uint i = 0; i < v.size; i++) res[i] = v[i] + s;
        return res;
    }

    public static VectorDouble operator -(VectorDouble v1, VectorDouble v2)
    {
        VectorDouble res = GetBase(v1, v2);
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++) res[i] = v1[i] - v2[i];
        return res;
    }
    public static VectorDouble operator -(VectorDouble v, double s)
    {
        VectorDouble res = new VectorDouble(v.size);
        for (uint i = 0; i < v.size; i++) res[i] = v[i] - s;
        return res;
    }

    public static VectorDouble operator *(VectorDouble v1, VectorDouble v2)
    {
        VectorDouble res = GetBase(v1, v2);
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++) res[i] = v1[i] * v2[i];
        return res;
    }
    public static VectorDouble operator *(VectorDouble v, double s)
    {
        VectorDouble res = new VectorDouble(v.size);
        for (uint i = 0; i < v.size; i++) res[i] = v[i] * s;
        return res;
    }

    public static VectorDouble operator /(VectorDouble v1, VectorDouble v2)
    {
        VectorDouble res = GetBase(v1, v2);
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++) res[i] = v2[i] != 0 ? v1[i] / v2[i] : 0;
        return res;
    }
    public static VectorDouble operator /(VectorDouble v, double s)
    {
        VectorDouble res = new VectorDouble(v.size);
        if (s == 0) return res;
        for (uint i = 0; i < v.size; i++) res[i] = v[i] / s;
        return res;
    }

    public static VectorDouble operator %(VectorDouble v1, VectorDouble v2)
    {
        VectorDouble res = GetBase(v1, v2);
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++) res[i] = v2[i] != 0 ? v1[i] % v2[i] : 0;
        return res;
    }
    public static VectorDouble operator %(VectorDouble v, double s)
    {
        VectorDouble res = new VectorDouble(v.size);
        if (s == 0) return res;
        for (uint i = 0; i < v.size; i++) res[i] = v[i] % s;
        return res;
    }

    public static VectorDouble operator |(VectorDouble v1, VectorDouble v2)
    {
        VectorDouble res = GetBase(v1, v2);
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++) res[i] = (long)v1[i] | (long)v2[i];
        return res;
    }
    public static VectorDouble operator |(VectorDouble v, byte s)
    {
        VectorDouble res = new VectorDouble(v.size);
        for (uint i = 0; i < v.size; i++) res[i] = (long)v[i] | s;
        return res;
    }

    public static VectorDouble operator ^(VectorDouble v1, VectorDouble v2)
    {
        VectorDouble res = GetBase(v1, v2);
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++) res[i] = (long)v1[i] ^ (long)v2[i];
        return res;
    }
    public static VectorDouble operator ^(VectorDouble v, byte s)
    {
        VectorDouble res = new VectorDouble(v.size);
        for (uint i = 0; i < v.size; i++) res[i] = (long)v[i] ^ s;
        return res;
    }

    public static VectorDouble operator <<(VectorDouble v, int s)
    {
        VectorDouble res = new VectorDouble(v.size);
        for (uint i = 0; i < v.size; i++) res[i] = (long)v[i] << s;
        return res;
    }
    public static VectorDouble operator >>(VectorDouble v, int s)
    {
        VectorDouble res = new VectorDouble(v.size);
        for (uint i = 0; i < v.size; i++) res[i] = (long)v[i] >> s;
        return res;
    }

    public static bool operator ==(VectorDouble v1, VectorDouble v2)
    {
        if (ReferenceEquals(v1, v2)) return true;
        if (v1 is null || v2 is null) return false;
        if (v1.size != v2.size) return false;
        for (uint i = 0; i < v1.size; i++)
            if (v1[i] != v2[i]) return false;
        return true;
    }
    public static bool operator !=(VectorDouble v1, VectorDouble v2) => !(v1 == v2);

    public static bool operator >(VectorDouble v1, VectorDouble v2)
    {
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++)
            if (!(v1[i] > v2[i])) return false;
        return true;
    }
    public static bool operator >=(VectorDouble v1, VectorDouble v2)
    {
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++)
            if (!(v1[i] >= v2[i])) return false;
        return true;
    }
    public static bool operator <(VectorDouble v1, VectorDouble v2)
    {
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++)
            if (!(v1[i] < v2[i])) return false;
        return true;
    }
    public static bool operator <=(VectorDouble v1, VectorDouble v2)
    {
        uint min = Math.Min(v1.size, v2.size);
        for (uint i = 0; i < min; i++)
            if (!(v1[i] <= v2[i])) return false;
        return true;
    }

    public override bool Equals(object obj) => obj is VectorDouble v && this == v;
    public override int GetHashCode() => FArray.GetHashCode();
}