using Xunit;
using Lab4;
using System;

namespace Lab4;

public class Lab4Tests
{
    [Fact]
    public void ATriangle_Indexer_ReturnsCorrectValues()
    {
        var triangle = new ATriangle(3, 4, 10);

        Assert.Equal(3, triangle[0]);
        Assert.Equal(4, triangle[1]);
        Assert.Equal(10, triangle[2]);
    }

    [Fact]
    public void ATriangle_OperatorPlusPlus_IncreasesSides()
    {
        var triangle = new ATriangle(3, 4, 10);
        triangle++;

        Assert.Equal(4, triangle[0]);
        Assert.Equal(5, triangle[1]);
    }

    [Fact]
    public void VectorDouble_Addition_DifferentSizes()
    {
        var v1 = new VectorDouble(3, 5.0);
        var v2 = new VectorDouble(2, 2.0);

        var res = v1 + v2;

        Assert.Equal((uint)3, res.Size);
        Assert.Equal(7.0, res[0]);
        Assert.Equal(5.0, res[2]);
    }

    [Fact]
    public void VectorDouble_Comparison_CorrectLogic()
    {
        var v1 = new VectorDouble(2, 10.0);
        var v2 = new VectorDouble(2, 5.0);

        Assert.True(v1 > v2);
        Assert.False(v1 < v2);
        Assert.True(v1 != v2);
    }

    [Fact]
    public void MatrixDouble_MultiplicationByVector()
    {
        var matrix = new MatrixDouble(2, 2, 5.0);
        var vector = new VectorDouble(2);
        vector[0] = 1;
        vector[1] = 2;

        var res = matrix * vector;

        Assert.Equal(15.0, res[0]);
        Assert.Equal(15.0, res[1]);
    }

    [Fact]
    public void MatrixDouble_SingleIndexer_Calculation()
    {
        var matrix = new MatrixDouble(2, 2);
        matrix[0, 0] = 1;
        matrix[0, 1] = 2;
        matrix[1, 0] = 3;
        matrix[1, 1] = 4;

        Assert.Equal(1.0, matrix[0]);
        Assert.Equal(2.0, matrix[1]);
        Assert.Equal(3.0, matrix[2]);
        Assert.Equal(4.0, matrix[3]);
    }

    [Fact]
    public void VectorDouble_ErrorCode_OutOfBounds()
    {
        var v = new VectorDouble(2);
        _ = v[10];

        Assert.Equal(-1, v.ErrorCode);
    }

    [Fact]
    public void MatrixDouble_Addition_WithScalar()
    {
        var matrix = new MatrixDouble(2, 2, 5.0);
        var res = matrix + 10.0;

        Assert.Equal(15.0, res[0, 0]);
        Assert.Equal(15.0, res[1, 1]);
    }

    [Fact]
    public void ATriangle_ImplicitStringConversion()
    {
        var triangle = new ATriangle(3, 4, 10);
        string s = triangle;

        Assert.Equal("3, 4, 10", s);
    }

    [Fact]
    public void MatrixDouble_Comparison_GreaterOrEqual()
    {
        var m1 = new MatrixDouble(2, 2, 10.0);
        var m2 = new MatrixDouble(2, 2, 10.0);

        Assert.True(m1 >= m2);
        Assert.True(m1 <= m2);
    }
}