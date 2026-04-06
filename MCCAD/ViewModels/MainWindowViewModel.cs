using System.Collections.Generic;
using System.Collections.ObjectModel;
using ReactiveUI;

namespace MCCAD.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private OvalView _ov;
    private PolygonView _pv;
    private LineView _lv;

    public OvalView Ov
    {
        get => _ov;
        set => this.RaiseAndSetIfChanged(ref _ov, value);
    }

    public PolygonView Pv
    {
        get => _pv;
        set => this.RaiseAndSetIfChanged(ref _pv, value);
    }

    public LineView Lv
    {
        get => _lv;
        set => this.RaiseAndSetIfChanged(ref _lv, value);
    }

    public int A { get; set; }
    public string Greeting { get; set; }

    public ObservableCollection<IFigureView> Figures { get; set; } = [];
}