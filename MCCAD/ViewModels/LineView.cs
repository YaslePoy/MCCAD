using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.Json;
using Avalonia.Controls.Shapes;
using MCCAD.Models;
using ReactiveUI;
using Line = MCCAD.Models.Line;

namespace MCCAD.ViewModels;

public delegate void ShemeUpdate(List<IntPoint> points, IFigureView view);

public delegate void ListUpdate();

public interface IFigureView
{
    void Rebuild();
    public event ShemeUpdate OnNewSheme;
    PositionVM Position { get; set; }
    public string Name { get; set; }
    string Save();
}

public interface IFigureDeserializer
{
    bool TryDeserialize(string data, out IFigureView view);
}

public class LineView : ReactiveObject, IFigureView
{
    private static int _counter = 1;

    public LineView()
    {
        Position = new PositionVM
        {
            Chanded = Rebuild
        };
        Name = "Line " + _counter++;
    }

    public event ShemeUpdate OnNewSheme;
    public PositionVM Position { get; set; }
    public string Name { get; set; }

    public string Save()
    {
        var data = new Data() { Angle = Angle, Lenght = lenght, Position = Position, Name = Name };
        return "line " + JsonSerializer.Serialize(data);
    }

    private double angle = 45;
    private int lenght = 10;

    public int Lenght
    {
        get => lenght;
        set
        {
            this.RaiseAndSetIfChanged(ref lenght, value);
            Rebuild();
        }
    }

    public int Angle
    {
        get => (int)angle;
        set
        {
            this.RaiseAndSetIfChanged(ref angle, value);
            Rebuild();
        }
    }


    public void Rebuild()
    {
        var endPoint = HPoint.Vector(angle == 90 ? Math.PI / 2 : angle / 360 * Math.Tau) * lenght;

        Line line = new Line(HPoint.Zero, endPoint);
        var shape = line.GetPixels();
        shape = shape.Select(i => new IntPoint(i.X, -i.Y)).ToList();
        var yMove = shape.Select(p => p.Y).Min();
        shape = shape.Select(p => new IntPoint(p.X, p.Y - yMove)).ToList();
        OnNewSheme?.Invoke(shape, this);
    }

    public class Data
    {
        public string Name { get; set; }
        public int Angle { get; set; }
        public int Lenght { get; set; }
        public PositionVM Position { get; set; }
    }

    public class Deserializer : IFigureDeserializer
    {
        public bool TryDeserialize(string data, out IFigureView? view)
        {
            if (!data.StartsWith("line"))
            {
                view = null;
                return false;
            }

            var parsed = JsonSerializer.Deserialize<Data>(data.Substring(data.IndexOf(' ') + 1));
            view = new LineView()
                { Name = parsed.Name, Lenght = parsed.Lenght, Position = parsed.Position, Angle = parsed.Angle };
            return true;
        }
    }
}

public class PolygonView : ReactiveObject, IFigureView
{
    public event ShemeUpdate OnNewSheme;
    public PositionVM Position { get; set; }
    public string Name { get; set; }

    public class Data
    {
        public string Name { get; set; }
        public int Corners { get; set; }
        public int Radius { get; set; }
        public PositionVM Position { get; set; }
    }

    public class Deserializer : IFigureDeserializer
    {
        public bool TryDeserialize(string data, out IFigureView? view)
        {
            if (!data.StartsWith("polygon"))
            {
                view = null;
                return false;
            }

            var parsed = JsonSerializer.Deserialize<Data>(data.Substring(data.IndexOf(' ') + 1));

            view = new PolygonView()
                { Name = parsed.Name, radius = parsed.Radius, Position = parsed.Position, corners = parsed.Corners };
            return true;
        }
    }

    public string Save()
    {
        var data = new Data { Corners = corners, Radius = Radius, Position = Position, Name = Name };
        return "polygon " + JsonSerializer.Serialize(data);
    }

    private int corners = 3;
    private int radius = 5;
    private int rotate;

    private static int _counter = 1;

    public PolygonView()
    {
        Position = new PositionVM
        {
            Chanded = Rebuild
        };
        Name = "Polygon " + _counter++;
    }

    public int Rotate
    {
        get { return rotate; }
        set
        {
            this.RaiseAndSetIfChanged(ref rotate, value);
            Rebuild();
        }
    }

    public int Radius
    {
        get { return radius; }
        set
        {
            this.RaiseAndSetIfChanged(ref radius, value);
            Rebuild();
        }
    }

    public int Corners
    {
        get { return corners; }
        set
        {
            this.RaiseAndSetIfChanged(ref corners, value);
            Rebuild();
        }
    }

    public void Rebuild()
    {
        List<IntPoint> shape = new List<IntPoint>();

        void DrawFromTo(HPoint s, HPoint e)
        {
            var line = new Line(s, e);

            var linePixs = line.GetPixels();
            shape.AddRange(linePixs);
        }

        var len = radius - 1;
        double alpha = Math.Tau / corners;
        var start = new HPoint();
        for (int i = 0; i < corners; i++)
        {
            double a = alpha * i;
            var vec = HPoint.Vector(a) * len + start;
            vec.Round();
            DrawFromTo(start, vec);
            start = vec;
        }

        shape = shape.Distinct().ToList();
        var xMove = shape.Select(p => p.X).Min();
        var yMove = shape.Select(p => p.Y).Min();
        shape = shape.Select(p => new IntPoint(p.X - xMove, p.Y - yMove)).ToList();
        //var line = new Line(pts[0], pts[1]);
        //shape.AddRange(line.GetPixels());
        //line = new Line(pts[1], pts[2]);
        //shape.AddRange(line.GetPixels());
        //line = new Line(pts[2], pts[0]);
        //shape.AddRange(line.GetPixels());
        //LinkedList<HPoint> vecs = new LinkedList<HPoint>(pts);
        //var start = vecs.First;
        //while (null != start.Next)
        //{
        //    var end = start.Next.Value;
        //    DrawFromTo(start.Value, end);
        //    start = start.Next;
        //}
        //DrawFromTo(vecs.First.Value, vecs.Last.Value);
        OnNewSheme?.Invoke(shape, this);
    }
}

public class OvalView : ReactiveObject, IFigureView
{
    int width = 10;
    int heigh = 10;
    int top;
    int bottom = 10;
    int left = 0;
    int right = 10;

    public int Width
    {
        get => width;
        set
        {
            this.RaiseAndSetIfChanged(ref width, value);
            if (width < right)
                right = width;
            Rebuild();
        }
    }

    public int Heigth
    {
        get => heigh;
        set
        {
            this.RaiseAndSetIfChanged(ref heigh, value);
            if (bottom > heigh)
                bottom = heigh;
            Rebuild();
        }
    }

    public int TopLimit
    {
        get => top;
        set
        {
            this.RaiseAndSetIfChanged(ref top, value);
            Rebuild();
        }
    }

    public int BottomLimit
    {
        get => bottom;
        set
        {
            this.RaiseAndSetIfChanged(ref bottom, value);
            Rebuild();
        }
    }

    public int LeftLimit
    {
        get => left;
        set
        {
            this.RaiseAndSetIfChanged(ref left, value);
            Rebuild();
        }
    }

    public int RightLimit
    {
        get => right;
        set
        {
            this.RaiseAndSetIfChanged(ref right, value);
            Rebuild();
        }
    }

    public event ShemeUpdate? OnNewSheme;
    public PositionVM Position { get; set; }
    public string Name { get; set; }

    public class Data
    {
        public string Name { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
        public int Top { get; set; }
        public int Bottom { get; set; }
        public int Left { get; set; }
        public int Right { get; set; }
        public PositionVM Position { get; set; }
    }

    public class Deserializer : IFigureDeserializer
    {
        public bool TryDeserialize(string data, out IFigureView? view)
        {
            if (!data.StartsWith("oval"))
            {
                view = null;
                return false;
            }

            var parsed = JsonSerializer.Deserialize<Data>(data.Substring(data.IndexOf(' ') + 1));
            view = new OvalView
            {
                Name =  parsed.Name,
                bottom =  parsed.Bottom,
                top =   parsed.Top,
                heigh =   parsed.Height,
                left =    parsed.Left,
                right =    parsed.Right,
                Position = parsed.Position,
                width =  parsed.Width,
            };
            return true;
        }
    }
    
    public string Save()
    {
        var data = new Data
        {
            Height = heigh, Width = width, Position = Position, Name = Name, Top = top, Bottom = bottom, Left = left,
            Right = right
        };
        return "oval " + JsonSerializer.Serialize(data);
    }

    public double NormalizedLenth(double x, double y)
    {
        var hWidth = width / 2;
        var hHeith = heigh / 2;
        return new Vector2((float)(x / hWidth), (float)(y / hHeith)).Length();
    }

    private static int _counter = 1;

    public OvalView()
    {
        Position = new PositionVM
        {
            Chanded = Rebuild
        };
        Name = "Oval " + _counter++;
    }

    public void Rebuild()
    {
        int RoundToInt(double value) => (int)Math.Round(value);
        var shape = new List<IntPoint>();
        var halfWidth = RoundToInt(width / 2);
        var halfHeight = RoundToInt(heigh / 2);
        List<int> yRange = Enumerable.Range(-halfHeight, heigh).ToList();
        var xRange = Enumerable.Range(-halfWidth, width).ToList();

        void addNormalized(int x, int y)
        {
            shape.Add(new IntPoint(x + RoundToInt(halfWidth), y + RoundToInt(halfHeight)));
        }

        bool evenWidth = width % 2 == 0;
        bool evenHeight = heigh % 2 == 0;
        int move = evenHeight ? 1 : 0;
        int maxH = halfHeight - move;
        foreach (var x in xRange)
        {
            double lX = x;
            lX = x > 0 && evenWidth ? x + 1 : x;
            int y = (int)Math.Ceiling(Math.Sqrt(1 - Math.Pow(lX / (double)halfWidth, 2)) * halfHeight);
            shape.Add(new IntPoint(x, y - move));
            shape.Add(new IntPoint(x, -y));
            yRange.Remove(y - move);
            yRange.Remove(-y);
        }

        move = width % 2 == 0 ? 1 : 0;
        foreach (var y in yRange)
        {
            double lY = y;
            lY = y > 0 && evenHeight ? y + 1 : y;
            int x = (int)Math.Ceiling(Math.Sqrt(1 - Math.Pow(lY / (double)halfHeight, 2)) * halfWidth);
            shape.Add(new IntPoint(x - move, y));
            shape.Add(new IntPoint(-x, y));
        }

        int maxW = halfWidth - move;
        shape = shape.Select(i => new IntPoint(i.X + halfWidth, i.Y + halfHeight)).ToList();
        shape = shape.Where(i => i.Y >= top && i.Y <= bottom && i.X <= right && i.X >= left).ToList();
        OnNewSheme?.Invoke(shape, this);
    }
}