using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using MCCAD.Models;
using MCCAD.ViewModels;

namespace MCCAD.Views;

public partial class MainWindow : Window
{
    public Dictionary<IFigureView, Canvas> _cache = new();
    public bool mark = true;
    int blockSize = 15;

    private bool switching = false;
    private MainWindowViewModel DC => DataContext as MainWindowViewModel;

    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {

    }


    void DrawShape(List<IntPoint> points, IFigureView view)
    {
        if (!_cache.TryGetValue(view, out Canvas canvas))
        {
            canvas = new Canvas();
            _cache.Add(view, canvas);
            ShemeChanvas.Children.Add(canvas);
        }
        canvas.Children.Clear();

        canvas.Width = points.Select(i => i.X).Max() * blockSize;
        canvas.Height = points.Select(i => i.Y).Max() * blockSize;
        Dictionary<IntPoint, string> markup = new Dictionary<IntPoint, string>();

        if (mark)
        {
            var lined = points.OrderBy(i => i.Y).GroupBy(i => i.Y);
            foreach (var l in lined)
            {
                if (l.Count() < 3)
                    continue;
                var line = l.OrderBy(i => i.X).ToList();
                var linePoint = new List<int> { 0 };
                for (int i = 0; i < line.Count; i++)
                {
                    if (i != line.Count - 1 && line[i].X != line[i + 1].X - 1)
                    {
                        linePoint.Add(i);
                        linePoint.Add(i + 1);
                    }
                }

                linePoint.Add(line.Count - 1);

                var linesIds = linePoint.Chunk(2);
                foreach (var microLineId in linesIds)
                {
                    var micloLine = line.Skip(microLineId[0]).Take(microLineId[1] - microLineId[0] + 1).ToList();
                    if (micloLine.Count > 2)
                    {
                        markup.Add(micloLine.First(), "←");
                        markup.Add(micloLine.Last(), "→");
                        markup.Add(micloLine[micloLine.Count / 2], micloLine.Count.ToString());
                    }
                }
            }

            lined = points.OrderBy(i => i.X).GroupBy(i => i.X);
            foreach (var l in lined)
            {
                if (l.Count() < 3)
                    continue;
                var line = l.OrderBy(i => i.Y).ToList();
                var linePoint = new List<int>() { 0 };
                for (int i = 0; i < line.Count; i++)
                {
                    if (i != line.Count - 1 && line[i].Y != line[i + 1].Y - 1)
                    {
                        linePoint.Add(i);
                        linePoint.Add(i + 1);
                    }
                }

                linePoint.Add(line.Count - 1);

                var linesIds = linePoint.Chunk(2);
                foreach (var microLineId in linesIds)
                {
                    var micloLine = line.Skip(microLineId[0]).Take(microLineId[1] - microLineId[0] + 1).ToList();
                    if (micloLine.Count > 2)
                    {
                        if (!markup.TryAdd(micloLine.First(), "↑"))
                        {
                            markup[micloLine.First()] = "+";
                        }

                        if (!markup.TryAdd(micloLine.Last(), "↓"))
                        {
                            markup[micloLine.Last()] = "+";
                        }

                        markup.Add(micloLine[micloLine.Count / 2], micloLine.Count.ToString());
                    }
                }
            }
        }

        foreach (var point in points)
        {
            Border block = new Border();
            block.Height = blockSize;
            block.Width = blockSize;
            block.BorderThickness = new Thickness(2);
            block.Background = new SolidColorBrush(Colors.LightGray);
            block.DataContext = point;
            block.PointerEntered += (sender, e) => { CurrentBlock.Text = (sender as Border).DataContext.ToString(); };
            if (mark)
            {
                if (markup.TryGetValue(point, out var text))
                    block.Child = new TextBlock
                    {
                        Text = text, HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center, FontSize = 10
                    };
            }

            Canvas.SetLeft(block, (point.X + view.Position.X) * blockSize);
            Canvas.SetTop(block, (point.Y + view.Position.Y) * blockSize);
            canvas.Children.Add(block);
        }

        canvas.Width = blockSize * (points.Select(i => i.X).Max() + 5);
        canvas.Height = blockSize * (points.Select(i => i.Y).Max() + 5);

        TotalTB.Text = points.Count.ToString();
    }


    private void Slider_ValueChanged(object? sender, RangeBaseValueChangedEventArgs rangeBaseValueChangedEventArgs)
    {
        if (ShemeChanvas == null)
            return;
        var e = rangeBaseValueChangedEventArgs;
        ShemeChanvas.RenderTransform = new ScaleTransform() { ScaleX = e.NewValue / 100, ScaleY = e.NewValue / 100 };
        // ShemeChanvas.transf.LayoutTransform = new ScaleTransform() { ScaleX = e.NewValue / 95, ScaleY = e.NewValue / 95 };
        ScaleTB.Text = Math.Round(rangeBaseValueChangedEventArgs.NewValue) + "%";
    }

    private void CreateShape(object? sender, RoutedEventArgs routedEventArgs)
    {
        try
        {
            var x = (sender as Control).Tag;
            switch (x)
            {
                case "Ov":
                    DC.Ov = new OvalView();
                    DC.Ov.OnNewSheme += DrawShape;
                    DC.Ov.Rebuild();
                    DC.Figures.Add(DC.Ov);
                    SetupVisiblePanel(0);
                    break;
                case "Pv":
                    DC.Pv = new PolygonView();
                    DC.Pv.OnNewSheme += DrawShape;
                    DC.Pv.Rebuild();
                    DC.Figures.Add(DC.Pv);
                    SetupVisiblePanel(1);
                    break;
                case "Lv":
                    DC.Lv = new LineView();
                    DC.Lv.OnNewSheme += DrawShape;
                    DC.Lv.Rebuild();
                    DC.Figures.Add(DC.Lv);
                    SetupVisiblePanel(2);
                    break;
            }
        }
        catch (Exception exception)
        {
        }
    }

    private void SetupSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (Layers.SelectedItem == null)
        {
            return;
        }

        switching = true;
        switch (Layers.SelectedItem)
        {
            case OvalView ov:
                DC.Ov = ov;
                SetupVisiblePanel(0);
                break;
            case PolygonView pv:
                DC.Pv = pv;
                SetupVisiblePanel(1);
                break;
            case LineView lv:
                DC.Lv = lv;
                SetupVisiblePanel(2);
                break;
        }
    }

    private void SetupVisiblePanel(int index)
    {
        for (var i = 0; i < ToolsTab.Children.Count; i++)
        {
            ToolsTab.Children[i].IsVisible = i == index;
        }
    }
}