using System;

namespace Lab4;

public class MatrixDouble
{
    protected double[,] DArray;
    protected uint n, m;
    protected int codeError;
    protected static int num_mf = 0;

    public MatrixDouble()
    {
        n = 1;
        m = 1;
        DArray = new double[1, 1] { { 0 } };
        num_mf++;
    }

    public MatrixDouble(uint row, uint col)
    {
        n = row;
        m = col;
        DArray = new double[n, m];
        num_mf++;
    }

    public MatrixDouble(uint row, uint col, double initValue)
    {
        n = row;
        m = col;
        DArray = new double[n, m];

        for (uint i = 0; i < n; i++)
            for (uint j = 0; j < m; j++)
                DArray[i, j] = initValue;

        num_mf++;
    }

    ~MatrixDouble()
    {
        Console.WriteLine("Матрицю видалено");
    }

    public void Input()
    {
        for (uint i = 0; i < n; i++)
        {
            for (uint j = 0; j < m; j++)
            {
                Console.Write($"[{i},{j}]: ");
                double.TryParse(Console.ReadLine(), out DArray[i, j]);
            }

        }

    }

    public void Display()
    {
        for (uint i = 0; i < n; i++)
        {
            for (uint j = 0; j < m; j++)
                Console.Write(DArray[i, j] + "\t");

            Console.WriteLine();
        }

    }

    public void SetValues(double val)
    {
        for (uint i = 0; i < n; i++)
            for (uint j = 0; j < m; j++)
                DArray[i, j] = val;

    }

    public static int CountMatrices() => num_mf;
    public uint Rows => n;
    public uint Cols => m;
    public int ErrorCode { get => codeError; set => codeError = value; }

    public double this[uint i, uint j]
    {
        get
        {
            if (i >= n || j >= m)
            {
                codeError = -1;
                return 0;
            }

            return DArray[i, j];
        }
        set
        {
            if (i >= n || j >= m)
                codeError = -1;
            else
                DArray[i, j] = value;
        }
    }

    public double this[uint k]
    {
        get
        {
            uint i = k / m;
            uint j = k % m;

            if (i >= n)
            {
                codeError = -1;
                return 0;
            }

            return DArray[i, j];
        }
        set
        {
            uint i = k / m;
            uint j = k % m;

            if (i >= n)
                codeError = -1;
            else
                DArray[i, j] = value;
        }
    }

    public static MatrixDouble operator ++(MatrixDouble mat)
    {
        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                mat.DArray[i, j]++;

        return mat;
    }

    public static MatrixDouble operator --(MatrixDouble mat)
    {
        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                mat.DArray[i, j]--;

        return mat;
    }

    public static bool operator true(MatrixDouble mat)
    {
        if (mat.n == 0 || mat.m == 0)
            return false;

        foreach (var x in mat.DArray)
            if (x == 0)
                return false;

        return true;
    }

    public static bool operator false(MatrixDouble mat)
    {
        if (mat.n == 0 || mat.m == 0)
            return true;

        foreach (var x in mat.DArray)
            if (x == 0)
                return true;

        return false;
    }

    public static bool operator !(MatrixDouble mat) => mat.n != 0 && mat.m != 0;

    public static MatrixDouble operator ~(MatrixDouble mat)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = (double)(~(long)mat.DArray[i, j]);

        return res;
    }

    private static MatrixDouble GetBase(MatrixDouble m1, MatrixDouble m2)
    {
        return new MatrixDouble(Math.Max(m1.n, m2.n), Math.Max(m1.m, m2.m));
    }

    public static MatrixDouble operator +(MatrixDouble m1, MatrixDouble m2)
    {
        MatrixDouble res = GetBase(m1, m2);
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                res[i, j] = m1[i, j] + m2[i, j];

        return res;
    }

    public static MatrixDouble operator +(MatrixDouble mat, double s)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = mat[i, j] + s;

        return res;
    }

    public static MatrixDouble operator -(MatrixDouble m1, MatrixDouble m2)
    {
        MatrixDouble res = GetBase(m1, m2);
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                res[i, j] = m1[i, j] - m2[i, j];

        return res;
    }

    public static MatrixDouble operator -(MatrixDouble mat, double s)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = mat[i, j] - s;

        return res;
    }

    public static MatrixDouble operator *(MatrixDouble m1, MatrixDouble m2)
    {
        MatrixDouble res = new MatrixDouble(m1.n, m2.m);

        if (m1.m != m2.n)
            return res;

        for (uint i = 0; i < m1.n; i++)
            for (uint j = 0; j < m2.m; j++)
                for (uint k = 0; k < m1.m; k++)
                    res[i, j] += m1[i, k] * m2[k, j];

        return res;
    }

    public static VectorDouble operator *(MatrixDouble mat, VectorDouble vec)
    {
        VectorDouble res = new VectorDouble(mat.n);

        if (mat.m != vec.Size)
            return res;

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i] += mat[i, j] * vec[j];

        return res;
    }

    public static MatrixDouble operator *(MatrixDouble mat, double s)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = mat[i, j] * s;

        return res;
    }

    public static MatrixDouble operator /(MatrixDouble m1, MatrixDouble m2)
    {
        MatrixDouble res = GetBase(m1, m2);
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                res[i, j] = m2[i, j] != 0 ? m1[i, j] / m2[i, j] : 0;

        return res;
    }

    public static MatrixDouble operator /(MatrixDouble mat, double s)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        if (s == 0)
            return res;

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = mat[i, j] / s;

        return res;
    }

    public static MatrixDouble operator %(MatrixDouble m1, MatrixDouble m2)
    {
        MatrixDouble res = GetBase(m1, m2);
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                res[i, j] = m2[i, j] != 0 ? m1[i, j] % m2[i, j] : 0;

        return res;
    }

    public static MatrixDouble operator %(MatrixDouble mat, uint s)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        if (s == 0)
            return res;

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = mat[i, j] % s;

        return res;
    }

    public static MatrixDouble operator |(MatrixDouble m1, MatrixDouble m2)
    {
        MatrixDouble res = GetBase(m1, m2);
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                res[i, j] = (double)((long)m1[i, j] | (long)m2[i, j]);

        return res;
    }

    public static MatrixDouble operator |(MatrixDouble mat, double s)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = (double)((long)mat[i, j] | (long)s);

        return res;
    }

    public static MatrixDouble operator ^(MatrixDouble m1, MatrixDouble m2)
    {
        MatrixDouble res = GetBase(m1, m2);
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                res[i, j] = (double)((long)m1[i, j] ^ (long)m2[i, j]);

        return res;
    }

    public static MatrixDouble operator ^(MatrixDouble mat, double s)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = (double)((long)mat[i, j] ^ (long)s);

        return res;
    }

    public static MatrixDouble operator >>(MatrixDouble mat, ushort s)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = (double)((long)mat[i, j] >> s);

        return res;
    }

    public static MatrixDouble operator <<(MatrixDouble mat, ushort s)
    {
        MatrixDouble res = new MatrixDouble(mat.n, mat.m);

        for (uint i = 0; i < mat.n; i++)
            for (uint j = 0; j < mat.m; j++)
                res[i, j] = (double)((long)mat[i, j] << s);

        return res;
    }

    public static bool operator ==(MatrixDouble m1, MatrixDouble m2)
    {
        if (ReferenceEquals(m1, m2))
            return true;

        if (m1 is null || m2 is null)
            return false;

        if (m1.n != m2.n || m1.m != m2.m)
            return false;

        for (uint i = 0; i < m1.n; i++)
            for (uint j = 0; j < m1.m; j++)
                if (m1[i, j] != m2[i, j])
                    return false;

        return true;
    }

    public static bool operator !=(MatrixDouble m1, MatrixDouble m2) => !(m1 == m2);

    public static bool operator >(MatrixDouble m1, MatrixDouble m2)
    {
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                if (!(m1[i, j] > m2[i, j]))
                    return false;

        return true;
    }

    public static bool operator >=(MatrixDouble m1, MatrixDouble m2)
    {
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                if (!(m1[i, j] >= m2[i, j]))
                    return false;

        return true;
    }

    public static bool operator <(MatrixDouble m1, MatrixDouble m2)
    {
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                if (!(m1[i, j] < m2[i, j]))
                    return false;

        return true;
    }

    public static bool operator <=(MatrixDouble m1, MatrixDouble m2)
    {
        uint minN = Math.Min(m1.n, m2.n);
        uint minM = Math.Min(m1.m, m2.m);

        for (uint i = 0; i < minN; i++)
            for (uint j = 0; j < minM; j++)
                if (!(m1[i, j] <= m2[i, j]))
                    return false;

        return true;
    }

    public override bool Equals(object obj) => obj is MatrixDouble m && this == m;
    public override int GetHashCode() => DArray.GetHashCode();
}