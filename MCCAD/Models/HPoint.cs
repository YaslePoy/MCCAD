using System;
using ReactiveUI;

namespace MCCAD.Models;

public struct HPoint
{

    public static readonly HPoint Zero = new HPoint(0, 0);
    public double X, Y;

    public HPoint(double x, double y)
    {
        X = x;
            
        Y = y;
    }

    public static HPoint operator +(HPoint p1, HPoint p2) => new HPoint(p1.X + p2.X, p1.Y + p2.Y);
    public static HPoint operator -(HPoint p1, HPoint p2) => new HPoint(p1.X - p2.X, p1.Y - p2.Y);
    public static HPoint operator *(HPoint p1, double k) => new HPoint(p1.X * k, p1.Y * k);

    public void Round()
    {
        X = Math.Round(X);
        Y = Math.Round(Y);
    }
    public static HPoint Vector(double angle)
    {
        return new HPoint(Math.Cos(angle), Math.Sin(angle));
    }
    public override string ToString()
    {
        return $"X:{Math.Round(X, 3)}; Y:{Math.Round(Y, 3)}";
    }
    public IntPoint ToIntPoint()
    {
        var ret = new IntPoint();
        ret.X = (int)Math.Round(X);
        ret.Y = (int)Math.Round(Y);
        return ret;
    }
    public double Lenght => Math.Sqrt(X * X + Y * Y);
    public HPoint Resuffled() => new HPoint(Y, X);
}

public struct IntPoint
{
    public int X;
    public int Y;
    
    public int XPos { get => X; set => X = value; }
    
    public IntPoint(int x, int y)
    {
        X = x;
        Y = y;
    }

    public static IntPoint operator +(IntPoint x, IntPoint y)
    {
        return new IntPoint(x.X + y.X, x.Y + y.Y);
    }
    public static IntPoint operator -(IntPoint x, IntPoint y)
    {
        return new IntPoint(x.X - y.X, x.Y - y.Y);
    }
    public static bool operator ==(IntPoint x, IntPoint y) => x.X == y.X && x.Y == y.Y;
    public static bool operator != (IntPoint x, IntPoint y) => x.X != y.X || x.Y != y.Y;
    public override string ToString()
    {
        return $"X:{X}; Y:{Y}";
    }
}