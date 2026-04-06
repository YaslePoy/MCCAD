using System;
using ReactiveUI;

namespace MCCAD.ViewModels;

public class PositionVM : ReactiveObject
{
    private int _x;
    private int _y;

    public int X
    {
        get => _x;
        set
        {
            this.RaiseAndSetIfChanged(ref _x, value);
            Chanded?.Invoke();
        }
    }

    public int Y
    {
        get => _y;
        set
        {
            this.RaiseAndSetIfChanged(ref _y, value); 
            Chanded?.Invoke();
        }
    }

    public Action Chanded;
}