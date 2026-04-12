using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using MCCAD.Models;
using ReactiveUI;

namespace MCCAD.ViewModels;

public class DrawingsCollectionViewModel : ViewModelBase, IRoutableViewModel
{
    public DrawingsCollectionViewModel(IScreen hostScreen)
    {
        HostScreen = hostScreen;
        User = CadDBContext.User;
    }

    public string? UrlPathSegment { get; } = Guid.NewGuid().ToString();
    public IScreen HostScreen { get; }

    public User User { get; set; }
    public ObservableCollection<Drawing> Drawings { get; set; } = [];
    public Drawing? SelectedDrawing { get; set; }
    public ICommand Exit => ReactiveCommand.Create(() => HostScreen.Router.NavigateBack.Execute());

    public ICommand Open => ReactiveCommand.Create(() =>
    {
        if (SelectedDrawing != null)
            HostScreen.Router.Navigate.Execute(new DrawingViewModel(HostScreen, SelectedDrawing!));
    });

    public ICommand Delete => ReactiveCommand.Create(() =>
    {
        if (SelectedDrawing != null)
        {
            if (SelectedDrawing.Id != 0)
            {
                CadDBContext.Instance.Drawings.Remove(SelectedDrawing);
                CadDBContext.Instance.SaveChanges();
            }

            Drawings.Remove(SelectedDrawing);
        }
    });

    public ICommand Save => ReactiveCommand.Create(() =>
    {
        if (SelectedDrawing == null) return;
        if (SelectedDrawing.Id == 0)
        {
            CadDBContext.Instance.Drawings.Add(SelectedDrawing);
        }
        else
        {
            CadDBContext.Instance.Drawings.Update(SelectedDrawing);
        }

        CadDBContext.Instance.SaveChanges();
    });

    public ICommand Create => ReactiveCommand.Create(() =>
    {
        var dr = new Drawing();
        dr.User = User;
        Drawings.Add(dr);
        SelectedDrawing = dr;
    });

    public string SelectedDrawingName
    {
        get => (SelectedDrawing ?? new Drawing()).Name;
        set
        {
            if (SelectedDrawing != null)
                SelectedDrawing.Name = value;
        }
    }
}