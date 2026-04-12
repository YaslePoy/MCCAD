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
using ReactiveUI.Avalonia;

namespace MCCAD.Views;

public partial class DrawingView : ReactiveUserControl<DrawingViewModel>
{
    public Dictionary<IFigureView, Canvas> _cache = new();
    public bool mark = true;
    private const int BlockSize = 15;

    private bool _switching;

    public DrawingView()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        if (ViewModel != null)
        {
            foreach (var viewModelFigure in ViewModel.Figures)
            {
                viewModelFigure.OnNewSheme += DrawShape;
                viewModelFigure.Rebuild();
            }
        }
    }


    void DrawShape(List<IntPoint> points, IFigureView view)
    {
        if (!_cache.TryGetValue(view, out Canvas canvas))
        {
            canvas = new Canvas();
            _cache.Add(view, canvas);
            SchemeCanvas.Children.Add(canvas);
        }

        canvas.Children.Clear();

        canvas.Width = points.Select(i => i.X).Max() * BlockSize;
        canvas.Height = points.Select(i => i.Y).Max() * BlockSize;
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
            block.Height = BlockSize;
            block.Width = BlockSize;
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

            Canvas.SetLeft(block, (point.X + view.Position.X) * BlockSize);
            Canvas.SetTop(block, (point.Y + view.Position.Y) * BlockSize);
            canvas.Children.Add(block);
        }

        canvas.Width = BlockSize * (points.Select(i => i.X).Max() + 5);
        canvas.Height = BlockSize * (points.Select(i => i.Y).Max() + 5);

        TotalTB.Text = points.Count.ToString();
    }


    private void Slider_ValueChanged(object? sender, RangeBaseValueChangedEventArgs rangeBaseValueChangedEventArgs)
    {
        if (SchemeCanvas == null)
            return;
        var e = rangeBaseValueChangedEventArgs;
        SchemeCanvas.RenderTransform = new ScaleTransform() { ScaleX = e.NewValue / 100, ScaleY = e.NewValue / 100 };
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
                    ViewModel.Ov = new OvalView();
                    ViewModel.Ov.OnNewSheme += DrawShape;
                    ViewModel.Ov.Rebuild();
                    ViewModel.Figures.Add(ViewModel.Ov);
                    SetupVisiblePanel(0);
                    break;
                case "Pv":
                    ViewModel.Pv = new PolygonView();
                    ViewModel.Pv.OnNewSheme += DrawShape;
                    ViewModel.Pv.Rebuild();
                    ViewModel.Figures.Add(ViewModel.Pv);
                    SetupVisiblePanel(1);
                    break;
                case "Lv":
                    ViewModel.Lv = new LineView();
                    ViewModel.Lv.OnNewSheme += DrawShape;
                    ViewModel.Lv.Rebuild();
                    ViewModel.Figures.Add(ViewModel.Lv);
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

        _switching = true;
        switch (Layers.SelectedItem)
        {
            case OvalView ov:
                ViewModel.Ov = ov;
                SetupVisiblePanel(0);
                break;
            case PolygonView pv:
                ViewModel.Pv = pv;
                SetupVisiblePanel(1);
                break;
            case LineView lv:
                ViewModel.Lv = lv;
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